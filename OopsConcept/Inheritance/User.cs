public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public User() : this(0, string.Empty, 0) { }

    public User(int id, string name, int Age)
    {
        this.Id = id;
        this.Name = name;
        this.Age = Age;
    }
    //toString override
    public override string ToString()
    {
        return $"User[ Id: {Id}, Name: {Name}, Age: {Age} ]";
    }
}
public class Customer : User
{
    public string Membership { get; set; }
    public Customer() : this(0, string.Empty, 0, string.Empty) { }
    public Customer(int id, string name, int age, string membership) : base(id, name, age)
    {
        this.Membership = membership;
    }
    public override string ToString()
    {
        return $"Customer[ Id: {base.Id}, Name: {base.Name}, Age: {base.Age}, Membership: {this.Membership} ]";
    }
}


public class AppUser
{
    public static void M1()
    {
        User cust = new Customer(1, "John Doe", 30, "Gold");
        Console.WriteLine(cust);
    }
}
