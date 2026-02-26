using AutoMapper;
using ChatSense.Application.DTOs.Response;
using ChatSense.Application.Interfaces;
using ChatSense.Application.Interfaces.External;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Application.Interfaces.IProcessor;
using ChatSense.Application.Interfaces.IRepo;
using ChatSense.Application.UseCases;
using ChatSense.Application.UseCases.User;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Company;
using ChatSense.Infrastructure.DTOs.Conversations;
using ChatSense.Infrastructure.DTOs.Product;
using ChatSense.Infrastructure.DTOs.User;
using ChatSense.Infrastructure.External;
using ChatSense.Infrastructure.Mappers;
using ChatSense.Infrastructure.Persistence;
using ChatSense.Infrastructure.Presenters;
using ChatSense.Infrastructure.Processor;
using ChatSense.Infrastructure.Repositories;
using ChatSense.Infrastructure.Settings;
using ChatSense.Infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ML;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ChatSenseDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
// Inject mappers
builder.Services.AddScoped<IMapper<UserCreateDTO, User>, UserMapper>();
builder.Services.AddScoped<IMapper<UserUpdateDTO, User>, UserUpdateMapper>();
builder.Services.AddScoped<IMapper<CompanyCreateDTO, Company>, CompanyMapper>();
builder.Services.AddScoped<IMapper<CompanyUpdateDTO, Company>, CompanyUpdateMapper>();
builder.Services.AddScoped<IMapper<ProductCreateDTO, Entity>, ProductMapper>();

//inject presenters
builder.Services.AddScoped<IPresenter<User, UserViewModel>, UserPresenter>();
builder.Services.AddScoped<IPresenter<Company, CompanyViewModel>, CompanyPresenter>();

//inject Repositories
builder.Services.AddScoped<ICrudRepo<User>, UserRepo>();
builder.Services.AddScoped<ICrudRepo<Company>, CompanyRepo>();
builder.Services.AddScoped<ICrudRepo<Entity>, ProductRepo>();

//inject UseCase
#region User
builder.Services.AddScoped<CreateUseCase<User, UserViewModel, UserCreateDTO>>();
builder.Services.AddScoped<GetUseCase<User, UserViewModel>>();
builder.Services.AddScoped<UpdateUseCase<User, UserUpdateDTO>>();
builder.Services.AddScoped<DeleteUseCase<User>>();
builder.Services.AddScoped<GetAllUseCase<User, UserViewModel>>();
#endregion
#region Company
builder.Services.AddScoped<CreateUseCase<Company, CompanyViewModel, CompanyCreateDTO>>();
builder.Services.AddScoped<GetUseCase<Company, CompanyViewModel>>();
builder.Services.AddScoped<UpdateUseCase<Company, CompanyUpdateDTO>>();
builder.Services.AddScoped<DeleteUseCase<Company>>();
builder.Services.AddScoped<GetAllUseCase<Company, CompanyViewModel>>();
#endregion
#region Product
builder.Services.AddScoped<CreateUseCase<Entity, ProductViewModel, ProductCreateDTO>>();
#endregion

// Processors
builder.Services.AddScoped<IPreProcessor<ProductCreateDTO>, ProductProcessor>();
builder.Services.AddScoped<IPreProcessor<CreateConversationDTO>, CreateConversationProcessor>();
builder.Services.AddScoped<IPreProcessor<SendMessageDTO>, SendMessageProcessor>();
builder.Services.AddScoped<IPreProcessor<CreateOrderFromChatDTO>, CreateOrderFromChatProcessor>();

// External Service
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("Cloudinary") ?? throw new Exception("Cloudinary settings not found"));
builder.Services.AddScoped<ICloudinaryInterface, CloudinaryService>();

// AI Provider Service (Ollama - Local)
builder.Services.Configure<ChatSense.Infrastructure.External.OllamaSettings>(builder.Configuration.GetSection("Ollama"));
builder.Services.AddHttpClient<IAiProvider, OllamaService>();

// Payment Service
builder.Services.Configure<ChatSense.Infrastructure.External.PaymentSettings>(builder.Configuration.GetSection("Payment"));
builder.Services.AddHttpClient<IPaymentService, PaymentService>();

// WhatsApp Service
builder.Services.Configure<ChatSense.Infrastructure.External.WhatsAppSettings>(builder.Configuration.GetSection("WhatsApp"));
builder.Services.AddHttpClient<IWhatsAppService, WhatsAppService>();
// messenger service
builder.Services.Configure<ChatSense.Infrastructure.External.MessengerSettings>(builder.Configuration.GetSection("Messenger"));
builder.Services.AddHttpClient<IMessengerService, MessengerService>();

// Conversation Context Builder (prompts dinámicos)
builder.Services.AddScoped<IConversationContextBuilder, ConversationContextBuilder>();

// Chat Repositories
builder.Services.AddScoped<ICrudRepo<Conversation>, ConversationRepo>();
builder.Services.AddScoped<IMessageCrudRepo, MessageRepo>();
builder.Services.AddScoped<ICrudRepo<Message>, MessageRepo>();
builder.Services.AddScoped<ICrudRepo<Order>, OrderRepo>();
builder.Services.AddScoped<ICrudRepo<Entity>, ProductRepo>();
builder.Services.AddScoped<ICrudRepo<Company>, CompanyRepo>();

// Chat Mappers
builder.Services.AddScoped<IMapper<CreateConversationDTO, Conversation>, ConversationMapper>();
builder.Services.AddScoped<IMapper<SendMessageDTO, Message>, MessageMapper>();
builder.Services.AddScoped<IMapper<CreateOrderFromChatDTO, Order>, OrderMapper>();

// Chat Presenters
builder.Services.AddScoped<IPresenter<Conversation, ConversationDTO>, ConversationPresenter>();
builder.Services.AddScoped<IPresenter<Message, MessageDTO>, MessagePresenter>();
builder.Services.AddScoped<IPresenter<Order, OrderResponseDTO>, OrderPresenter>();

// Chat Use Cases - using generics
#region Chat
builder.Services.AddScoped<CreateUseCase<Conversation, ConversationDTO, CreateConversationDTO>>();
builder.Services.AddScoped<GetUseCase<Conversation, ConversationDTO>>();
builder.Services.AddScoped<CreateUseCase<Message, MessageDTO, SendMessageDTO>>();
builder.Services.AddScoped<CreateUseCase<Order, OrderResponseDTO, CreateOrderFromChatDTO>>();
#endregion

// registrar el modelo
builder.Services.AddPredictionEnginePool<IntentData, Prediction>()
    .FromFile(Path.Combine(AppContext.BaseDirectory, "MLModels", "IntentModel.zip"));
builder.Services.AddScoped<IDetectIntentionService, DetectIntentionService>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();


app.Run();

