using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Application.Interfaces.External;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Application.Interfaces.IRepo;
using ChatSense.Application.UseCases;
using ChatSense.Application.UseCases.User;
using ChatSense.Domain.Entities;
using ChatSense.Domain.Enums;
using ChatSense.Infrastructure.DTOs.Conversations;
using ChatSense.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ChatSense.WebAPI.Controllers
{
    /// <summary>
    /// Controller para manejar conversaciones de chat
    /// Soporta múltiples canales: Web y WhatsApp
    /// Proporciona contexto personalizado por empresa
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly CreateUseCase<Conversation, ConversationDTO, CreateConversationDTO> _createConversationUseCase;
        private readonly GetUseCase<Conversation, ConversationDTO> _getConversationUseCase;
        private readonly CreateUseCase<Message, MessageDTO, SendMessageDTO> _createMessageUseCase;
        private readonly CreateUseCase<Order, OrderResponseDTO, CreateOrderFromChatDTO> _createOrderUseCase;
        private readonly IMessageCrudRepo _messageRepository;
        private readonly ICrudRepo<Entity> _productRepository;
        private readonly ICrudRepo<Company> _companyRepository;
        private readonly IConversationContextBuilder _contextBuilder;
        private readonly IAiProvider _aiProvider;
        private readonly IWhatsAppService _whatsAppService;
        private readonly IConfiguration _configuration;
        private readonly IMessengerService _messengerService;
        // crear una tarea en un hilo despues de la respuesta
        private readonly IServiceScopeFactory _scopeFactory;

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> _activeRequests = new();

        public ChatController(
            CreateUseCase<Conversation, ConversationDTO, CreateConversationDTO> createConversationUseCase,
            GetUseCase<Conversation, ConversationDTO> getConversationUseCase,
            CreateUseCase<Message, MessageDTO, SendMessageDTO> createMessageUseCase,
            CreateUseCase<Order, OrderResponseDTO, CreateOrderFromChatDTO> createOrderUseCase,
            IMessageCrudRepo messageRepository,
            ICrudRepo<Entity> productRepository,
            ICrudRepo<Company> companyRepository,
            IConversationContextBuilder contextBuilder,
            IAiProvider aiProvider,
            IWhatsAppService whatsAppService,
            IConfiguration configuration,
            IMessengerService messengerService,
            IServiceScopeFactory scopeFactory
            )
        {
            _createConversationUseCase = createConversationUseCase;
            _getConversationUseCase = getConversationUseCase;
            _createMessageUseCase = createMessageUseCase;
            _createOrderUseCase = createOrderUseCase;
            _messageRepository = messageRepository;
            _productRepository = productRepository;
            _companyRepository = companyRepository;
            _contextBuilder = contextBuilder;
            _aiProvider = aiProvider;
            _whatsAppService = whatsAppService;
            _configuration = configuration;
            _messengerService = messengerService;
            _scopeFactory = scopeFactory;
        }

        /// <summary>
        /// Crea una nueva conversación de chat
        /// </summary>
        [HttpPost("conversations")]
        public async Task<ActionResult<ConversationDTO>> CreateConversation([FromBody] CreateConversationDTO dto)
        {
            try
            {
                var conversationId = await _createConversationUseCase.Execute(dto);
                var result = await _getConversationUseCase.ExecuteAsync(conversationId);
                return CreatedAtAction(nameof(GetConversation), new { id = conversationId }, result);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene una conversación con su historial de mensajes
        /// </summary>
        [HttpGet("conversations/{id}")]
        public async Task<ActionResult<ConversationDTO>> GetConversation(Guid id)
        {
            try
            {
                var result = await _getConversationUseCase.ExecuteAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Envía un mensaje y obtiene respuesta de IA
        /// Usa contexto personalizado basado en la empresa y sus productos
        /// </summary>
        [HttpPost("conversations/{conversationId}/messages")]
        public async Task<ActionResult<MessageResponseDTO>> SendMessage(Guid conversationId, [FromBody] SendMessageDTO dto)
        {
            try
            {
                dto.ConversationId = conversationId;

                // Obtener conversación para saber cuál es la empresa
                var conversation = await _getConversationUseCase.ExecuteAsync(conversationId);

                // Obtener empresa y sus productos
                var company = await _companyRepository.GetById(conversation.CompanyId);
                var products = await ((ProductRepo)_productRepository).GetByCompanyId(conversation.CompanyId);

                // Crear mensaje del usuario
                var userMessageId = await _createMessageUseCase.Execute(dto);

                // Obtener historial para contexto
                var messageHistory = await _messageRepository.GetByConversationId(conversationId);
                var aiHistory = messageHistory
                    .Where(m => m.Id != userMessageId)
                    .Select(m => new AiMessage(
                        m.Sender == MessageSender.User ? "user" : "assistant",
                        m.Content
                    ))
                    .ToList();

                // Construir system prompt personalizado con productos
                var systemPrompt = await _contextBuilder.BuildSystemPrompt(company, products);

                // Obtener respuesta de IA CON el system prompt personalizado
                var aiResponse = await _aiProvider.GetResponse(dto.Content, aiHistory, systemPrompt);

                // Crear mensaje de IA
                var aiMessageDto = new SendMessageDTO
                {
                    ConversationId = conversationId,
                    Content = aiResponse
                };
                await _createMessageUseCase.Execute(aiMessageDto);

                return Ok(new MessageResponseDTO
                {
                    MessageId = userMessageId,
                    UserMessage = dto.Content,
                    AiResponse = aiResponse,
                    CreatedAt = DateTime.UtcNow
                });
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Crea una orden desde una conversación
        /// Descuenta el stock automáticamente
        /// </summary>
        [HttpPost("orders")]
        public async Task<ActionResult<OrderResponseDTO>> CreateOrder([FromBody] CreateOrderFromChatDTO dto)
        {
            try
            {
                // Validar y descontar stock
                foreach (var item in dto.Items)
                {
                    var product = await _productRepository.GetById(item.ProductId);
                    if (product.Stock < item.Quantity)
                    {
                        return BadRequest(new { error = $"Stock insuficiente para {product.Name}" });
                    }
                }

                // Crear orden
                var orderId = await _createOrderUseCase.Execute(dto);

                // Descontar stock
                foreach (var item in dto.Items)
                {
                    var product = await _productRepository.GetById(item.ProductId);
                    var newStock = product.Stock - item.Quantity;
                    await ((ProductRepo)_productRepository).UpdateStock(item.ProductId, newStock);
                }

                return CreatedAtAction(nameof(GetConversation), new { id = dto.ConversationId },
                    new OrderResponseDTO { OrderId = orderId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Webhook para recibir mensajes de WhatsApp desde Meta
        /// Procesa el mensaje, crea conversación, obtiene IA response y envía de vuelta
        /// </summary>
        [HttpPost("webhooks/whatsapp")]
        public async Task<IActionResult> WhatsAppWebhook([FromBody] JsonElement body)
        {
            try
            {
                // Parsear webhook de Meta
                if (!body.TryGetProperty("entry", out var entries) || entries.GetArrayLength() == 0)
                    return Ok(new { status = "received" });

                var entry = entries[0];
                if (!entry.TryGetProperty("changes", out var changes) || changes.GetArrayLength() == 0)
                    return Ok(new { status = "received" });

                var change = changes[0];
                if (!change.TryGetProperty("value", out var value))
                    return Ok(new { status = "received" });

                // Extraer información del mensaje
                if (!value.TryGetProperty("messages", out var messages) || messages.GetArrayLength() == 0)
                    return Ok(new { status = "received" });

                var message = messages[0];
                if (!message.TryGetProperty("from", out var from) ||
                    !message.TryGetProperty("text", out var textObj) ||
                    !textObj.TryGetProperty("body", out var body_text))
                    return Ok(new { status = "received" });

                var senderPhone = from.GetString();
                var messageText = body_text.GetString();

                // Obtener el número de teléfono de la empresa (recipient_id)
                if (!value.TryGetProperty("metadata", out var metadata) ||
                    !metadata.TryGetProperty("phone_number_id", out var phoneNumberId))
                    return Ok(new { status = "received" });

                var recipientPhoneId = phoneNumberId.GetString();

                // Buscar empresa por WhatsAppPhoneNumberId
                var company = await ((CompanyRepo)_companyRepository).GetByWhatsAppPhoneNumberId(recipientPhoneId ?? "");
                if (company == null || company.Id == Guid.Empty)
                {
                    return Ok(new { status = "company_not_found" });
                }

                // Crear nueva conversación (se buscaría existente en implementación real)
                var createConvDto = new CreateConversationDTO
                {
                    CompanyId = company.Id,
                    Channel = ChannelType.WhatsApp,
                    ExternalId = senderPhone ?? ""
                };
                var conversationId = await _createConversationUseCase.Execute(createConvDto);
                var conversationDTO = await _getConversationUseCase.ExecuteAsync(conversationId);

                // Guardar mensaje del usuario
                var userDto = new SendMessageDTO
                {
                    ConversationId = conversationDTO.Id,
                    Content = messageText ?? ""
                };
                await _createMessageUseCase.Execute(userDto);

                // Obtener productos y contexto
                var products = await ((ProductRepo)_productRepository).GetByCompanyId(company.Id);

                // Obtener historial de mensajes
                var messageHistory = await _messageRepository.GetByConversationId(conversationDTO.Id);
                var aiHistory = messageHistory
                    .Where(m => m.Sender == MessageSender.User)
                    .Select(m => new AiMessage("user", m.Content))
                    .ToList();

                // Obtener respuesta de IA
                var aiResponse = await _aiProvider.GetResponse(messageText ?? "", aiHistory);

                // Guardar respuesta de IA
                var aiDto = new SendMessageDTO
                {
                    ConversationId = conversationDTO.Id,
                    Content = aiResponse
                };
                await _createMessageUseCase.Execute(aiDto);

                // Enviar respuesta por WhatsApp
                await _whatsAppService.SendMessage(senderPhone ?? "", aiResponse);

                return Ok(new { status = "processed", conversationId = conversationDTO.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Verifica webhook de WhatsApp
        /// </summary>
        [HttpGet("webhooks/whatsapp")]
        public IActionResult VerifyWhatsAppWebhook(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.challenge")] string challenge,
            [FromQuery(Name = "hub.verify_token")] string verifyToken)
        {
            // Leer el token de appsettings
            var whatsappToken = _configuration["WhatsApp:WebhookToken"];

            if (mode == "subscribe" && verifyToken == whatsappToken)
            {
                return Ok(challenge);
            }

            return Unauthorized();
        }
        [HttpPost("webhooks/messenger")]
        public async Task<IActionResult> MessengerWebhook([FromBody] JsonElement body)
        {
            try
            {
                if (!body.TryGetProperty("object", out var obj) || obj.GetString() != "page")
                    return Ok();

                var entry = body.GetProperty("entry")[0];
                var messaging = entry.GetProperty("messaging")[0];

                if (messaging.TryGetProperty("message", out var messageContent))
                {
                    if (messageContent.TryGetProperty("is_echo", out var isEcho) && isEcho.GetBoolean())
                        return Ok("EVENT_RECEIVED");

                    var messageText = messageContent.TryGetProperty("text", out var textProp) ? textProp.GetString() : null;
                    if (string.IsNullOrEmpty(messageText)) return Ok("EVENT_RECEIVED");

                    var psid = messaging.GetProperty("sender").GetProperty("id").GetString();
                    var pageId = messaging.GetProperty("recipient").GetProperty("id").GetString();

                    // --- PASO CRÍTICO: RESPUESTA INMEDIATA ---
                    // Ejecutamos la lógica pesada en una tarea separada sin 'await'
                    // verificar que los datos de psid y pageid no sean nulos
                    if (string.IsNullOrEmpty(psid) || string.IsNullOrEmpty(pageId)) return Ok("EVENT_RECEIVED");
                    _ = Task.Run(async () => await ProcesarIAEnSegundoPlano(psid, pageId, messageText));

                    // Retornamos OK de inmediato a Meta para que no reintente
                    return Ok("EVENT_RECEIVED");
                }

                return Ok("EVENT_RECEIVED");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en Messenger Webhook: {ex.Message}");
                return Ok();
            }
        }

        // 2. Método separado para la lógica de negocio
        private async Task ProcesarIAEnSegundoPlano(string psid, string pageId, string messageText)
        {
            if (!_activeRequests.TryAdd(psid, true)) return;

            // CREAMOS UN SCOPE NUEVO AQUÍ
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    // Resolvemos los repositorios desde el nuevo scope
                    var companyRepo = scope.ServiceProvider.GetRequiredService<ICrudRepo<Company>>();
                    var productRepo = scope.ServiceProvider.GetRequiredService<ICrudRepo<Entity>>();
                    var messageRepo = scope.ServiceProvider.GetRequiredService<IMessageCrudRepo>();
                    var contextBuilder = scope.ServiceProvider.GetRequiredService<IConversationContextBuilder>();
                    var aiProvider = scope.ServiceProvider.GetRequiredService<IAiProvider>();
                    var messengerService = scope.ServiceProvider.GetRequiredService<IMessengerService>();
                    var createConvUseCase = scope.ServiceProvider.GetRequiredService<CreateUseCase<Conversation, ConversationDTO, CreateConversationDTO>>();
                    var createMessageUseCase = scope.ServiceProvider.GetRequiredService<CreateUseCase<Message, MessageDTO, SendMessageDTO>>();
                    var detectIntention = scope.ServiceProvider.GetRequiredService<IDetectIntentionService>();
                    // detectamos la intencion del mensaje 
                    var intent = detectIntention.Detect(messageText);

                    // buscamos la compania por PageId
                    var company = await ((CompanyRepo)companyRepo).GetByWhatsAppPhoneNumberId(pageId ?? "");
                    var products = await ((ProductRepo)productRepo).GetByCompanyId(company.Id);
                    if (company == null) return;
                    // 2. Obtener productos y contexto
                    var systemPrompt = await contextBuilder.BuildSystemPrompt(company, products);

                    // 3. Gestionar conversación
                    var createConvDto = new CreateConversationDTO
                    {
                        CompanyId = company.Id,
                        Channel = ChannelType.Web,
                        ExternalId = psid ?? ""
                    };
                    var convId = await createConvUseCase.Execute(createConvDto);

                    // 4. Guardar mensaje usuario e historial
                    await createMessageUseCase.Execute(new SendMessageDTO { ConversationId = convId, Content = messageText });
                    var messageHistory = await messageRepo.GetByConversationId(convId);

                    string response;
                    if (intent == Intention.Greeting)
                    {
                        response = $"""Hola, bienvenido a {company.Name}. ¿En qué puedo ayudarte hoy? Puedo ayudarte con información de nuestros productos. """;
                    }
                    else if (intent == Intention.Catalogue)
                    {

                        response = $"""Aquí tienes nuestro catálogo de productos: \n\n{string.Join("\n", products.Select(p => $"- {p.Name}: {p.Description}"))}""";
                    }
                    else if (intent == Intention.viewCart)
                    {
                        response = $"""Este es tu carrito actual: \n\n{string.Join("\n", products.Select(p => $"- {p.Name}: {p.Description}"))}""";
                    }
                    else if (intent == Intention.addToCart)
                    {

                        var selectedProduct = products.FirstOrDefault(p =>
                        messageText.Contains(p.Name, StringComparison.OrdinalIgnoreCase));

                        if (selectedProduct != null)
                        {
                            
                            response = $"¡Claro! He añadido {selectedProduct.Name} a tu carrito. ¿Deseas algo más?";
                        }
                        else
                        {
                            response = "Detecté que quieres comprar algo, pero no encontré el producto. ¿Podrías decirme el nombre exacto?";
                        }
                    }
                    else if (intent == Intention.checkout)
                    {
                        response = $"""Procediendo al checkout. Gracias por tu compra. ¿Deseas confirmar la orden?""";
                    }
                    else
                    {
                        var aiHistory = messageHistory
                        .Select(m => new AiMessage(m.Sender == MessageSender.User ? "user" : "assistant", m.Content))
                        .ToList();

                        // 5. Llamada a IA
                        response = await aiProvider.GetResponse(messageText, aiHistory, systemPrompt);
                    }
                    // 6. Guardar y enviar respuesta
                    await createMessageUseCase.Execute(new SendMessageDTO { ConversationId = convId, Content = response });
                    await messengerService.SendMessage(psid ?? "", response, company.PageAccessToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en scope de segundo plano: {ex.Message}");
                }
                finally
                {
                    _activeRequests.TryRemove(psid, out _);
                }
            } // Aquí el scope se cierra correctamente al terminar la IA
        }
        [HttpGet("webhooks/messenger")]
        public IActionResult VerifyMessengerWebhook(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.challenge")] string challenge,
            [FromQuery(Name = "hub.verify_token")] string verifyToken)
        {
            var messengerToken = _configuration["Messenger:WebhookToken"];
            if (mode == "subscribe" && verifyToken == messengerToken)
            {
                return Ok(challenge);
            }
            return Unauthorized();
        }
    }
}
