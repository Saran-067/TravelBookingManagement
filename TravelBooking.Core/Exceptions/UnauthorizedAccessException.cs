namespace TravelBooking.Core.Exceptions
{
    public class UnauthorizedAccessException(string msg)
        :
        Exception(msg)
    {
    }
}
