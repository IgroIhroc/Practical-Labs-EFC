namespace Shopping.Models;

public sealed record CustomersPage(IReadOnlyList<Customer> Customers, string Sort, string Search);

public sealed record SupermarketsPage(IReadOnlyList<Supermarket> Supermarkets, int Page, int TotalPages);
