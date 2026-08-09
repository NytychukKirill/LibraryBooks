document.addEventListener("DOMContentLoaded", () => {
    const contentDiv = document.getElementById("book-content");

    // Получаем ID из URL
    const pathParts = window.location.pathname.split('/');
    const bookId = pathParts[pathParts.length - 1];

    // Запрашиваем данные из базы
    fetch(`/books/${bookId}`)
        .then(response => {
            if (!response.ok) {
                throw new Error("Book not found");
            }
            return response.json();
        })
        .then(book => {
            // Отрисовываем данные на странице и добавляем кнопки
            contentDiv.innerHTML = `
                <h1 class="book-title">${book.title}</h1>
                <h3 class="book-author">By ${book.author}</h3>
                <div class="book-description">
                    <p>${book.description}</p>
                </div>
                
                <!-- Блок с кнопками редактирования и удаления -->
                <div class="book-actions">
                    <a href="/book/edit/${book.id}" class="btn-edit">Edit</a>
                    <button id="btn-delete" class="btn-delete" data-id="${book.id}">Delete</button>
                </div>
            `;

            // Навешиваем обработчик события на кнопку Delete
            // Навешиваем обработчик события на кнопку Delete
            document.getElementById("btn-delete").addEventListener("click", () => {
                if (confirm("Are you sure you want to delete this book?")) {

                    // Отправляем DELETE-запрос на сервер
                    fetch(`/books/${book.id}`, {
                        method: 'DELETE'
                    })
                        .then(response => {
                            if (response.ok) {
                                alert("Book deleted successfully!");
                                // После успешного удаления сразу возвращаем пользователя на главную
                                window.location.href = '/';
                            } else {
                                alert("Error deleting the book.");
                            }
                        })
                        .catch(error => {
                            console.error('Error:', error);
                            alert("Network error.");
                        });
                }
            });
        })
        .catch(error => {
            console.error('Error:', error);
            contentDiv.innerHTML = `<p class="error">Error loading book details or book does not exist.</p>`;
        });
});