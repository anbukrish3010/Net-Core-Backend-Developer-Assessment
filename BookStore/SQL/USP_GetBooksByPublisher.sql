CREATE PROCEDURE USP_GetBooksByPublisher
AS
BEGIN
    SELECT *
    FROM Books
    ORDER BY Publisher,
             AuthorLastName,
             AuthorFirstName,
             Title
END