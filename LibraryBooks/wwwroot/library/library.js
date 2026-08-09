document.addEventListener("DOMContentLoaded", () => {
    const booksListContainer = document.getElementById("books-list");

    function renderBooks(books) {
        booksListContainer.innerHTML = "";

        if (books.length === 0) {
            booksListContainer.innerHTML = "<p>The library is currently empty. Add your first book!</p>";
            return;
        }

        // Перебираем книги, которые пришли из базы данных
        books.forEach(book => {
            const bookLink = document.createElement("a");
            bookLink.href = `/book/${book.id}`;
            bookLink.className = "book-item";

            bookLink.innerHTML = `
                <div class="book-title">${book.title}</div>
                <div class="book-author">${book.author}</div>
            `;

            booksListContainer.appendChild(bookLink);
        });
    }

    // Делаем реальный запрос к нашему C# бэкенду
    fetch('/books')
        .then(response => response.json())
        .then(data => {
            // Передаем полученные данные в функцию отрисовки
            renderBooks(data);
        })
        .catch(error => {
            console.error('Error loading books:', error);
            booksListContainer.innerHTML = "<p style='color:red;'>Failed to load data.</p>";
        });
});