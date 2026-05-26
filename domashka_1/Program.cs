using domashki;

using Db db = new Db();

db.books.AddRange(
    new book() { Name = "The Adventures of Sherlock Holmes", genre = "detective" },
    new book() { Name = "Alice in Wonderland", genre = "Children’s Fiction" },
    new book() { Name = "The Prince and the Pauper", genre = "Children’s Fiction" },
    new book() { Name = "Winnie-the-Pooh", genre = "children's literature" }
    );

db.SaveChanges();