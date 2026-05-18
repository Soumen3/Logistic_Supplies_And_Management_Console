namespace SwiftShip.Exceptions
{
    public class ShipmentNotFoundException
        : Exception
    {
        public ShipmentNotFoundException()
        {
        }

        public ShipmentNotFoundException(
            string message
        )
            : base(message)
        {
        }

        public ShipmentNotFoundException(
            string message,
            Exception innerException
        )
            : base(message, innerException)
        {
        }
    }
}