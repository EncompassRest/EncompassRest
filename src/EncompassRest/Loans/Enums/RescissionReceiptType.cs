using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// RescissionReceiptType
    /// </summary>
    public enum RescissionReceiptType
    {
        /// <summary>
        /// Delivered by mail
        /// </summary>
        [Description("Delivered by mail")]
        DeliveredByMail = 0,
        /// <summary>
        /// Delivered in person
        /// </summary>
        [Description("Delivered in person")]
        DeliveredInPerson = 1,
        /// <summary>
        /// Delivered electronically
        /// </summary>
        [Description("Delivered electronically")]
        DeliveredElectronically = 2
    }
}