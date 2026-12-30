using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var s=new Schedule(); var t=DateTimeOffset.UnixEpoch; var a=s.Book("P01",t,t.AddHours(1)); Reject(()=>s.Book("p01",t.AddMinutes(30),t.AddHours(2))); s.Book("P01",t.AddHours(1),t.AddHours(2)); s.Book("P02",t,t.AddHours(1)); Reject(()=>s.Book("P03",t,t)); Check(s.Count==3); Check(s.Cancel(a.Id)); s.Book("P01",t,t.AddHours(1));
Console.WriteLine($"PASS: {passed} domain assertions");
