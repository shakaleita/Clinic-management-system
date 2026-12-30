namespace DS9.Domain;
public sealed record Appointment(Guid Id,string Practitioner,DateTimeOffset Start,DateTimeOffset End);
public sealed class Schedule {
  private readonly Dictionary<Guid,Appointment> bookings = new();
  public Appointment Book(string practitioner,DateTimeOffset start,DateTimeOffset end) {
    ArgumentException.ThrowIfNullOrWhiteSpace(practitioner); practitioner=practitioner.Trim();
    if(end<=start) throw new ArgumentException("Invalid interval");
    if(bookings.Values.Any(b=>StringComparer.OrdinalIgnoreCase.Equals(b.Practitioner,practitioner)&&start<b.End&&b.Start<end)) throw new InvalidOperationException("Conflict");
    var a=new Appointment(Guid.NewGuid(),practitioner,start,end); bookings.Add(a.Id,a); return a;
  }
  public bool Cancel(Guid id)=>bookings.Remove(id);
  public int Count=>bookings.Count;
}
