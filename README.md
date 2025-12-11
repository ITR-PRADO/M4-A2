# Actividad: Patrones Creacionales - Fábricas de Software

## Objetivo
El objetivo de esta actividad es demostrar la comprensión de los patrones de diseño del Método de Fábrica y de la Fábrica Abstracta.

## Escenario: Sistema de notificación multiplataforma
Una empresa de software está desarrollando un sistema de notificación que debe funcionar en múltiples plataformas (web, móvil, escritorio) y debe ser capaz de enviar diferentes tipos de mensajes (SMS, correo electrónico).

## Parte 1: Aplicación del patrón del método de fábrica

### Contexto
El equipo necesita crear un mecanismo flexible para generar instancias de diferentes tipos de mensajes (SMS o correo electrónico). La lógica para crear un mensaje específico (p. ej., cómo inicializar el objeto `EmailMessage` o `SMSMessage`) no debe estar directamente asociada al código que lo utiliza.

### Implementación

#### `IMessage.cs`
```csharp
namespace NotificationSystem
{
    public interface IMessage
    {
        string Send();
    }
}
```

#### `EmailMessage.cs`
```csharp
namespace NotificationSystem
{
    public class EmailMessage : IMessage
    {
        public string Send()
        {
            return "Sending Email Message.";
        }
    }
}
```

#### `SMSMessage.cs`
```csharp
namespace NotificationSystem
{
    public class SMSMessage : IMessage
    {
        public string Send()
        {
            return "Sending SMS Message.";
        }
    }
}
```

#### `MessageFactory.cs`
```csharp
namespace NotificationSystem
{
    public abstract class MessageFactory
    {
        public abstract IMessage CreateMessage();
    }
}
```

#### `EmailMessageFactory.cs`
```csharp
namespace NotificationSystem
{
    public class EmailMessageFactory : MessageFactory
    {
        public override IMessage CreateMessage()
        {
            return new EmailMessage();
        }
    }
}
```

#### `SMSMessageFactory.cs`
```csharp
namespace NotificationSystem
{
    public class SMSMessageFactory : MessageFactory
    {
        public override IMessage CreateMessage()
        {
            return new SMSMessage();
        }
    }
}
```

### Pregunta guía
**¿Cómo permite el método de fábrica que el código del cliente utilice diferentes tipos de mensajes sin saber exactamente qué clase concreta se está instanciando?**

El método de fábrica encapsula la lógica de creación de objetos en un método de fábrica (`CreateMessage()`) dentro de una jerarquía de clases de fábrica. El código cliente interactúa con la interfaz común `IMessage` y con la clase `MessageFactory` abstracta, solicitando un objeto a la fábrica sin conocer los detalles de cómo se instancia ese objeto concreto (EmailMessage o SMSMessage). Esto logra que el sistema sea más flexible y fácil de extender, ya que se pueden añadir nuevos tipos de mensajes y sus fábricas correspondientes sin modificar el código cliente existente.

## Parte 2: Aplicación del patrón de fábrica abstracta

### Contexto
Ahora, el sistema debe expandirse para ser compatible con las diferentes plataformas donde se ejecutan las notificaciones (web, móvil). Cada plataforma tiene su propio conjunto de componentes de interfaz de usuario para mostrar la notificación (p. ej., un `WebNotifier` y un `MobileNotifier`).

### Implementación

#### `MessageType.cs`
```csharp
namespace NotificationSystem
{
    public enum MessageType
    {
        Email,
        SMS
    }
}
```

#### `INotifier.cs`
```csharp
namespace NotificationSystem
{
    public interface INotifier
    {
        string DisplayNotification(string messageContent, MessageType messageType);
    }
}
```

#### `WebNotifier.cs`
```csharp
namespace NotificationSystem
{
    public class WebNotifier : INotifier
    {
        public string DisplayNotification(string messageContent, MessageType messageType)
        {
            MessageFactory factory;
            if (messageType == MessageType.Email)
            {
                factory = new EmailMessageFactory();
            }
            else
            {
                factory = new SMSMessageFactory();
            }
            IMessage message = factory.CreateMessage();
            return "Web Notification: " + messageContent + " - " + message.Send();
        }
    }
}
```

#### `MobileNotifier.cs`
```csharp
namespace NotificationSystem
{
    public class MobileNotifier : INotifier
    {
        public string DisplayNotification(string messageContent, MessageType messageType)
        {
            MessageFactory factory;
            if (messageType == MessageType.Email)
            {
                factory = new EmailMessageFactory();
            }
            else
            {
                factory = new SMSMessageFactory();
            }
            IMessage message = factory.CreateMessage();
            return "Mobile Notification: " + messageContent + " - " + message.Send();
        }
    }
}
```

#### `ICrossPlatformFactory.cs`
```csharp
namespace NotificationSystem
{
    public interface ICrossPlatformFactory
    {
        INotifier CreateNotifier();
    }
}
```

#### `WebPlatformFactory.cs`
```csharp
namespace NotificationSystem
{
    public class WebPlatformFactory : ICrossPlatformFactory
    {
        public INotifier CreateNotifier()
        {
            return new WebNotifier();
        }
    }
}
```

#### `MobilePlatformFactory.cs`
```csharp
namespace NotificationSystem
{
    public class MobilePlatformFactory : ICrossPlatformFactory
    {
        public INotifier CreateNotifier()
        {
            return new MobileNotifier();
        }
    }
}
```

### Pregunta guía
**¿Cómo garantiza Abstract Factory que una vez que se elige una plataforma (por ejemplo, `MobilePlatformFactory`), todos los componentes creados (como `MobileNotifier`) sean consistentes con esa plataforma?**

La Fábrica Abstracta (`ICrossPlatformFactory`) garantiza la consistencia al proporcionar una interfaz para crear familias de objetos relacionados o dependientes sin especificar sus clases concretas. Cada fábrica concreta (como `MobilePlatformFactory`) implementa estos métodos para crear productos específicos de una plataforma (como `MobileNotifier`). Una vez que el cliente elige y utiliza una fábrica concreta, todos los productos que crea esa fábrica pertenecerán automáticamente a la misma "familia" o plataforma, asegurando la cohesión y consistencia entre los componentes.

## Desafío opcional (crédito adicional)
Combine la solución: utilice la Fábrica abstracta para crear la familia de objetos de la plataforma (`WebPlatformFactory` crea un `WebNotifier`), y dentro del `Notifier`, utilice el Método de fábrica para determinar qué tipo de mensaje (`EmailMessage` o `SMSMessage`) debe enviar o mostrar el notificador.

Esta combinación se implementó modificando las clases `WebNotifier` y `MobileNotifier` para que, al mostrar una notificación, utilicen internamente un `MessageFactory` (ya sea `EmailMessageFactory` o `SMSMessageFactory`) para crear el tipo de mensaje apropiado. De esta manera, el `ICrossPlatformFactory` se encarga de proporcionar el notificador de la plataforma correcta, y ese notificador, a su vez, utiliza el método de fábrica para manejar la creación de mensajes específicos.

## Demostración (`Program.cs`)
```csharp
using System;

namespace NotificationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Factory Method Pattern Demo ---");
            MessageFactory emailFactory = new EmailMessageFactory();
            IMessage emailMessage = emailFactory.CreateMessage();
            Console.WriteLine(emailMessage.Send());

            MessageFactory smsFactory = new SMSMessageFactory();
            IMessage smsMessage = smsFactory.CreateMessage();
            Console.WriteLine(smsMessage.Send());

            Console.WriteLine("\n--- Abstract Factory Pattern Demo ---");
            ICrossPlatformFactory webFactory = new WebPlatformFactory();
            INotifier webNotifier = webFactory.CreateNotifier();
            Console.WriteLine(webNotifier.DisplayNotification("Hello from Web!", MessageType.Email));
            Console.WriteLine(webNotifier.DisplayNotification("Urgent SMS for Web!", MessageType.SMS));

            ICrossPlatformFactory mobileFactory = new MobilePlatformFactory();
            INotifier mobileNotifier = mobileFactory.CreateNotifier();
            Console.WriteLine(mobileNotifier.DisplayNotification("Hello from Mobile!", MessageType.Email));
            Console.WriteLine(mobileNotifier.DisplayNotification("Urgent SMS for Mobile!", MessageType.SMS));

            Console.ReadKey();
        }
    }
}
```
### Cómo ejecutar el código
1.  Navega hasta el directorio `NotificationSystem` en tu terminal.
2.  Ejecuta `dotnet run` para compilar y ejecutar la aplicación.

```