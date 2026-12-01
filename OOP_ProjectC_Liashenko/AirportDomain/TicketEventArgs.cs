public class TicketEventArgs : EventArgs
{
    public Ticket Ticket { get; }

    public TicketEventArgs(Ticket ticket)
    {
        if (ticket is null)
            throw new ArgumentNullException(nameof(ticket));
        Ticket = ticket;
    }
}
