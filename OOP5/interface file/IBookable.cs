namespace OOP5.interface_file
{
    internal interface IBookable
    {
        bool IsBooked { get; }
        void Book();
        void Cancel();
    }
}
