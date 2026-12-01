public interface IBookable
{

    Ticket Book(Passenger passenger, SeatClass seatClass);

    bool CancelBooking(string ticketNumber);

    int GetAvailableSeats();
}
