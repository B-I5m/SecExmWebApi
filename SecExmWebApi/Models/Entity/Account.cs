namespace SecExmWebApi.Entity;

public class Account:BaseEntity
{
    public string AccNum { get; set; }
    public string AccType { get; set; }
    public  int Balance { get; set; }
    public  long CustomerId { get; set; }
}
