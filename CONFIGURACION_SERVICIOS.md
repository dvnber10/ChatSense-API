# Guía de Configuración de Servicios Externos

## 1. API de Deepseek (IA)

### Registro y Obtener API Key

1. Ir a https://platform.deepseek.com
2. Crear una cuenta o iniciar sesión
3. Navegar a "API Keys"
4. Generar nuevo API Key
5. Copiar el key

### Configuración en appsettings.Development.json

```json
{
  "Deepseek": {
    "ApiKey": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
    "Model": "deepseek-chat",
    "Temperature": 0.7,
    "MaxTokens": 4096
  }
}
```

### Ejemplo de Prompt

El sistema automáticamente envía el historial de conversación al modelo. Puedes personalizar el comportamiento del chatbot mediante:

```csharp
// En SendMessageUseCase.cs, puedes agregar un prompt del sistema:
var systemPrompt = "Eres un asistente de ventas amable y conocedor de productos...";
```

---

## 2. Pagos con Stripe

### Registro y Obtener Credenciales

1. Ir a https://stripe.com
2. Crear cuenta
3. Dashboard → API keys
4. Copiar `Publishable key` y `Secret key`
5. Dashboard → Webhooks → Add endpoint
   - URL: `https://api.tudominio.com/api/chat/webhooks/stripe`
   - Seleccionar eventos: `payment_intent.succeeded`, `payment_intent.payment_failed`

### Configuración en appsettings.Development.json

```json
{
  "Payment": {
    "Provider": "stripe",
    "ApiKey": "pk_test_xxxxxxxxxxxxxxxxxxxx",
    "SecretKey": "sk_test_xxxxxxxxxxxxxxxxxxxx",
    "WebhookSecret": "whsec_xxxxxxxxxxxxxxxxxxxx"
  }
}
```

### Instalación de Paquete

```bash
dotnet add package Stripe.net
```

### Implementación Completa de Stripe

```csharp
// En PaymentService.cs, reemplazar GenerateStripePaymentLink:
private async Task<string> GenerateStripePaymentLink(
    Guid orderId, decimal amount, string currency, string description)
{
    var options = new SessionCreateOptions
    {
        PaymentMethodTypes = new List<string> { "card" },
        LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(amount * 100), // En centavos
                    Currency = currency.ToLower(),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = description
                    }
                },
                Quantity = 1
            }
        },
        Mode = "payment",
        SuccessUrl = $"https://tudominio.com/success?orderId={orderId}",
        CancelUrl = $"https://tudominio.com/cancel?orderId={orderId}",
        Metadata = new Dictionary<string, string>
        {
            { "orderId", orderId.ToString() }
        }
    };

    var service = new SessionService();
    var session = await service.CreateAsync(options);
    return session.Url;
}
```

---

## 3. WhatsApp Business API

### Requisitos Previos

1. Tener una Business Account de Meta/Facebook
2. Tener un número de teléfono verificado

### Obtener Credenciales

1. Ir a https://developers.facebook.com/
2. Crear una app o seleccionar una existente
3. Ir a WhatsApp → Getting Started
4. Obtener:
   - **Access Token**: Dashboard → Settings → Basic
   - **Phone Number ID**: WhatsApp → Configuration
   - **Business Account ID**: Settings → Basic
   - **Webhook Verify Token**: Crear uno personalizado (ej: "chatsense_2026")

### Configuración en appsettings.Development.json

```json
{
  "WhatsApp": {
    "AccessToken": "EAAn...xxxxxxxxxxxxxxxxxxxxxxxx",
    "PhoneNumberId": "123456789012345",
    "BusinessAccountId": "100000000000000",
    "WebhookToken": "chatsense_2026"
  }
}
```

### Configurar Webhook

1. En Facebook App Dashboard → WhatsApp → Configuration
2. En "Webhook URL" ingresa: `https://api.tudominio.com/api/chat/webhooks/whatsapp`
3. En "Verify Token" ingresa: `chatsense_2026`
4. Suscribirse a eventos: `messages`, `message_status`, `message_template_status_update`

### Probar Webhook Localmente con Ngrok

```bash
# Descargar ngrok si no lo tienes
# Crear account en https://ngrok.com y obtener authtoken

# Exponer app local
ngrok http https://localhost:5001

# Usar URL de ngrok en Facebook App:
# https://xxxx-xxx-xxx-x.ngrok.io/api/chat/webhooks/whatsapp
```

### Formato de Mensaje Recibido

```json
{
  "object": "whatsapp_business_account",
  "entry": [
    {
      "id": "123456789",
      "changes": [
        {
          "field": "messages",
          "value": {
            "messaging_product": "whatsapp",
            "metadata": {
              "display_phone_number": "15551234567",
              "phone_number_id": "123456789012345"
            },
            "contacts": [
              {
                "profile": {
                  "name": "John Doe"
                },
                "wa_id": "15551234567"
              }
            ],
            "messages": [
              {
                "from": "15551234567",
                "id": "wamid.xxx",
                "timestamp": "1671785631",
                "type": "text",
                "text": {
                  "body": "Hello!"
                }
              }
            ]
          }
        }
      ]
    }
  ]
}
```

### Procesar Webhook en SendMessageUseCase

```csharp
// Agregar método para procesar webhook:
public async Task<string> ProcessWhatsAppMessage(WhatsAppWebhookDTO webhook)
{
    // 1. Extraer número y mensaje
    // 2. Buscar/crear conversación
    // 3. Enviar a IA
    // 4. Responder por WhatsApp
    // Implementar lógica aquí...
}
```

---

## 4. Cloudinary (Imágenes/Upload)

Ya configurado, pero para referencia:

```json
{
  "Cloudinary": {
    "Url": "cloudinary://apikey:apisecret@cloud_name"
  }
}
```

---

## 5. Base de Datos

### Connection String SQL Server

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=servidor.database.windows.net;Database=chatsense;User Id=usuario;Password=contraseña;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
}
```

---

## Testing con Postman

### Crear Conversación
```
POST {{base_url}}/api/chat/conversations
{
  "companyId": "550e8400-e29b-41d4-a716-446655440000",
  "channel": 0,
  "externalId": "user_web_123"
}
```

### Enviar Mensaje
```
POST {{base_url}}/api/chat/conversations/{{conversation_id}}/messages
{
  "content": "¿Cuánto cuesta el producto X?"
}
```

### Crear Orden
```
POST {{base_url}}/api/chat/orders
{
  "conversationId": "{{conversation_id}}",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "items": [
    {
      "productId": "{{product_id}}",
      "quantity": 1,
      "unitPrice": 99.99
    }
  ],
  "currency": "USD"
}
```

---

## Variables de Entorno (Alternativa a appsettings)

```bash
export DEEPSEEK_APIKEY="sk-..."
export STRIPE_SECRETKEY="sk_test_..."
export WHATSAPP_ACCESSTOKEN="EAAn..."
```

Luego acceder en el código:
```csharp
var deepseekKey = Environment.GetEnvironmentVariable("DEEPSEEK_APIKEY");
```

---

## Checklist de Implementación

- [ ] API Key de Deepseek configurada y probada
- [ ] Credenciales de Stripe en desarrollo
- [ ] Webhook de Stripe registrado
- [ ] Credenciales de WhatsApp configuradas
- [ ] Webhook de WhatsApp verificado
- [ ] Base de datos migrada
- [ ] API corriendo sin errores
- [ ] Endpoints probados con Postman
- [ ] Respuestas de IA funcionando
- [ ] Órdenes y links de pago generándose

---

**Última actualización:** 10 de Febrero de 2026
