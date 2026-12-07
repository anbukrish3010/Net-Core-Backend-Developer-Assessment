CREATE PROCEDURE USP_GetBooksByAuthor
AS
BEGIN
    SELECT *
    FROM Books
    ORDER BY AuthorLastName,
             AuthorFirstName,
             Title
END