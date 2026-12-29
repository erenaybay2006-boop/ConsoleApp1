namespace ConsoleApp1;

internal sealed class Participant
{
    public Participant(int sequence, string fullName, string nationalId, string phone)
    {
        Sequence = sequence;
        FullName = fullName;
        NationalId = nationalId;
        Phone = phone;
    }

    public int Sequence { get; set; }
    public string FullName { get; set; }
    public string NationalId { get; set; }
    public string Phone { get; set; }
}
