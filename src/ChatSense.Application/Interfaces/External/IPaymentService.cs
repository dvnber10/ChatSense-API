namespace ChatSense.Application.Interfaces.External
{
    /// <summary>
    /// Interface para servicio de generación de links de pago
    /// </summary>
    public interface IPaymentService
    {
        /// <summary>
        /// Genera un link de pago para una orden
        /// </summary>
        /// <param name="orderId">ID de la orden</param>
        /// <param name="amount">Monto a pagar</param>
        /// <param name="currency">Moneda (USD, COP, etc.)</param>
        /// <param name="description">Descripción del pago</param>
        /// <returns>Link de pago generado</returns>
        Task<string> GeneratePaymentLink(Guid orderId, decimal amount, string currency, string description);

        /// <summary>
        /// Verifica el estado del pago
        /// </summary>
        /// <param name="orderId">ID de la orden</param>
        /// <returns>True si el pago fue completado</returns>
        Task<bool> VerifyPayment(Guid orderId);
    }
}
