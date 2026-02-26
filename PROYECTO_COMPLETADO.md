# ChatSense - Chat Inteligente con IA

## Descripción General

ChatSense es una plataforma de chat inteligente construida con **Clean Architecture** que permite a empresas:

- ✅ Interactuar con clientes a través de múltiples canales (Web y WhatsApp)
- 🤖 Proporcionar respuestas automáticas usando IA (Deepseek)
- 💳 Gestionar órdenes y generar links de pago
- 📦 Vender productos desde el inicio de la conversación hasta la entrega del link de pago

## Arquitectura

El proyecto sigue una arquitectura en capas limpia:

```
ChatSense/
├── ChatSense.Domain/              # Entidades del negocio
│   ├── Entities/                  # Conversation, Message, Order, etc.
│   ├── Enums/                     # ChannelType, ConversationState, etc.
│   └── Interfaces/                # Contratos del dominio
│
├── ChatSense.Application/         # Lógica de aplicación
│   ├── UseCases/                  # Use cases (CreateConversation, SendMessage, etc.)
│   └── Interfaces/                # Contratos de la aplicación
│       ├── External/              # IAiProvider, IPaymentService, IWhatsAppService
│       ├── IMapper/               # Mappers de DTOs a Entidades
│       ├── IPresenter/            # Presenters de Entidades a ViewModels
│       └── IProcessor/            # Procesadores de datos
│
├── ChatSense.Infrastructure/      # Implementaciones externas
│   ├── External/                  # DeepseekService, PaymentService, WhatsAppService
│   ├── Repositories/              # Acceso a base de datos
│   ├── Mappers/                   # Mapeos DTO ↔ Entidad
│   ├── Presenters/                # Presentadores Entidad ↔ ViewModel
│   ├── Persistence/               # DbContext y Modelos de BD
│   └── DTOs/                      # Data Transfer Objects
│
└── ChatSense.WebAPI/              # API REST
    ├── Controllers/               # Endpoints REST
    └── Program.cs                 # Configuración DI
```

## Flujo de Conversación

### 1. Crear una Conversación

```http
POST /api/chat/conversations
Content-Type: application/json

{
  "companyId": "550e8400-e29b-41d4-a716-446655440000",
  "channel": "Web",  // o "WhatsApp"
  "externalId": "session123"  // sessionId para Web, número para WhatsApp
}
```

**Respuesta:**
```json
{
  "id": "650e8400-e29b-41d4-a716-446655440001",
  "companyId": "550e8400-e29b-41d4-a716-446655440000",
  "state": "Started",
  "channel": "Web",
  "startUp": "2026-02-10T10:30:00Z",
  "messages": []
}
```

### 2. Enviar un Mensaje

```http
POST /api/chat/conversations/{conversationId}/messages
Content-Type: application/json

{
  "content": "¿Qué productos tienen en oferta?",
  "externalId": "session123"  // Número de WhatsApp si aplica
}
```

**Respuesta:**
```json
{
  "messageId": "750e8400-e29b-41d4-a716-446655440002",
  "userMessage": "¿Qué productos tienen en oferta?",
  "aiResponse": "Tenemos oferta en nuestros productos premium...",
  "createdAt": "2026-02-10T10:31:00Z",
  "conversationState": "BrowsingProducts"
}
```

### 3. Crear una Orden y Obtener Link de Pago

```http
POST /api/chat/orders
Content-Type: application/json

{
  "conversationId": "650e8400-e29b-41d4-a716-446655440001",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "items": [
    {
      "productId": "650e8400-e29b-41d4-a716-446655440003",
      "quantity": 2,
      "unitPrice": 29.99
    }
  ],
  "currency": "USD"
}
```

**Respuesta:**
```json
{
  "orderId": "850e8400-e29b-41d4-a716-446655440004",
  "totalAmount": 59.98,
  "paymentLink": "https://checkout.stripe.com/pay/xyz123",
  "status": "PaymentPending"
}
```

## Servicios Externos

### 1. Deepseek (IA)

**Configuración en `appsettings.json`:**

```json
{
  "Deepseek": {
    "ApiKey": "your_api_key",
    "Model": "deepseek-chat",
    "Temperature": 0.7,
    "MaxTokens": 4096
  }
}
```

**Características:**
- Genérica para cualquier proveedor de IA
- Interfaz `IAiProvider` que se puede implementar con ChatGPT, Claude, etc.
- Mantiene contexto de conversación

### 2. Pagos

**Configuración en `appsettings.json`:**

```json
{
  "Payment": {
    "Provider": "stripe",
    "ApiKey": "sk_test_...",
    "SecretKey": "sk_test_...",
    "WebhookSecret": "whsec_..."
  }
}
```

**Características:**
- Genera links de pago únicos por orden
- Soporta múltiples proveedores (Stripe, PayPal, etc.)

### 3. WhatsApp

**Configuración en `appsettings.json`:**

```json
{
  "WhatsApp": {
    "AccessToken": "your_token",
    "PhoneNumberId": "123456789",
    "BusinessAccountId": "987654321",
    "WebhookToken": "your_webhook_token"
  }
}
```

**Características:**
- Recibe mensajes de WhatsApp
- Envía respuestas automáticas de IA
- Webhook para procesar mensajes entrantes

## Endpoints de la API

### Chat
- `POST /api/chat/conversations` - Crear conversación
- `GET /api/chat/conversations/{id}` - Obtener conversación con historial
- `POST /api/chat/conversations/{id}/messages` - Enviar mensaje
- `POST /api/chat/orders` - Crear orden y obtener link de pago

### Webhooks
- `POST /api/chat/webhooks/whatsapp` - Recibir mensajes de WhatsApp
- `GET /api/chat/webhooks/whatsapp` - Verificar webhook de WhatsApp

## Instalación y Setup

### 1. Clonar el repositorio

```bash
cd /home/dvn/Documents/Development/C#\ .Net/ChatSense
```

### 2. Restaurar dependencias

```bash
dotnet restore
```

### 3. Ejecutar migraciones

```bash
cd src/ChatSense.WebAPI
dotnet ef database update
```

### 4. Configurar appsettings.Development.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your_connection_string"
  },
  "Deepseek": {
    "ApiKey": "sk-..."
  },
  "Payment": {
    "ApiKey": "sk_test_..."
  },
  "WhatsApp": {
    "AccessToken": "your_token"
  }
}
```

### 5. Ejecutar la aplicación

```bash
dotnet watch
```

La API estará disponible en `https://localhost:5001/swagger`

## Patrones de Diseño Utilizados

- **Clean Architecture**: Separación clara de responsabilidades
- **Repository Pattern**: Abstracción de acceso a datos
- **Dependency Injection**: Inyección de dependencias en Program.cs
- **Factory Pattern**: Creación de servicios externos
- **Strategy Pattern**: Múltiples proveedores de IA intercambiables

## Próximos Pasos

1. **Integración con Stripe**: Completar implementación de pagos
2. **Webhook de WhatsApp**: Procesar mensajes entrantes
3. **Base de datos**: Actualizar modelos si es necesario
4. **Tests**: Agregar tests unitarios e integración
5. **Logging**: Implementar logging distribuido
6. **Caché**: Agregar Redis para sesiones y conversaciones

## Estructura de Carpetas Actual

- ✅ Dominio definido
- ✅ Aplicación (Use Cases)
- ✅ Infraestructura (Servicios, Repositorios)
- ✅ API (Controllers, Endpoints)
- ⏭️ Tests
- ⏭️ Documentación adicional

## Contribuir

Para agregar nuevas características:

1. Crear la entidad en `ChatSense.Domain`
2. Crear interfaces en `ChatSense.Application`
3. Implementar en `ChatSense.Infrastructure`
4. Exponer en `ChatSense.WebAPI`

---

**Proyecto iniciado:** 10 de Febrero de 2026
**Arquitectura:** Clean Architecture con .NET 8
