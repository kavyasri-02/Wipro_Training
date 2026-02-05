using System;

namespace EnterpriseOrderProcessing
{
    // =========================
    // Known Business Exceptions
    // =========================
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }

    // =========================
    // Critical System Exception
    // =========================
    public class SystemFailureException : Exception
    {
        public SystemFailureException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    // =========================
    // Logger (Logs only Critical Errors)
    // =========================
    public static class Logger
    {
        public static void LogCritical(Exception ex)
        {
            Console.WriteLine("===== CRITICAL ERROR =====");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
        }
    }

    // =========================
    // Business Logic Layer
    // =========================
    public class OrderService
    {
        public void ProcessOrder(string orderId)
        {
            try
            {
                ValidateUserInput(orderId);
                CheckBusinessRules(orderId);
                CallExternalService();
                SaveOrderToDatabase();

                Console.WriteLine("Order processed successfully.");
            }
            catch (ValidationException)
            {
                // Known validation error – no logging
                Console.WriteLine("Invalid input provided.");
            }
            catch (BusinessRuleException)
            {
                // Known business rule violation – no logging
                Console.WriteLine("Order failed due to business rules.");
            }
            catch (Exception ex)
            {
                // Unexpected / critical exception
                Logger.LogCritical(ex);
                throw new SystemFailureException("Critical system failure occurred.", ex);
            }
        }

        private void ValidateUserInput(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                throw new ValidationException("Order ID is required.");
        }

        private void CheckBusinessRules(string orderId)
        {
            if (orderId == "BLOCKED")
                throw new BusinessRuleException("Order is blocked as per business policy.");
        }

        private void CallExternalService()
        {
            // Simulating external service failure
            throw new TimeoutException("Payment gateway timeout.");
        }

        private void SaveOrderToDatabase()
        {
            // Database save logic (simulated)
        }
    }

    // =========================
    // Application Entry Point
    // =========================
    class Program
    {
        static void Main(string[] args)
        {
            OrderService orderService = new OrderService();

            try
            {
                orderService.ProcessOrder("123");
            }
            catch (SystemFailureException)
            {
                Console.WriteLine("System is currently unavailable. Please try again later.");
            }
        }
    }
}

