document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("edit-book-form");
    const messageDiv = document.getElementById("form-message");
    const loadingMessage = document.getElementById("loading-message");
    const btnBack = document.getElementById("btn-back");

    // Вытаскиваем ID из URL (например, из /book/edit/123)
    const pathParts = window.location.pathname.split('/');
    const bookId = pathParts[pathParts.length - 1];

    // Настраиваем кнопку "Назад", чтобы она вела на страницу именно этой книги
    btnBack.href = `/book/${bookId}`;

    // 1. Загружаем текущие данные книги из базы
    fetch(`/books/${bookId}`)
        .then(response => {
            if (!response.ok) throw new Error("Book not found");
            return response.json();
        })
        .then(book => {
            // Заполняем форму данными из базы
            document.getElementById("title").value = book.title;
            document.getElementById("author").value = book.author;
            document.getElementById("description").value = book.description;

            // Прячем надпись "Загрузка" и показываем форму
            loadingMessage.style.display = "none";
            form.style.display = "flex";
        })
        .catch(error => {
            console.error('Error:', error);
            loadingMessage.textContent = "Error loading book data.";
            loadingMessage.style.color = "red";
        });

    // 2. Обрабатываем сохранение (отправку формы)
    form.addEventListener("submit", (e) => {
        e.preventDefault();

        const formData = new FormData(form);
        const updatedBookData = {
            id: bookId,
            title: formData.get("title"),
            author: formData.get("author"),
            description: formData.get("description")
        };

        // Отправляем PUT-запрос для обновления
        fetch(`/books/${bookId}`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(updatedBookData)
        })
            .then(response => {
                if (response.ok) {
                    messageDiv.textContent = "Book updated successfully!";
                    messageDiv.className = "message success";
                    // Возвращаем на страницу книги через секунду
                    setTimeout(() => window.location.href = `/book/${bookId}`, 1000);
                } else {
                    messageDiv.textContent = "Error updating the book.";
                    messageDiv.className = "message error";
                }
            })
            .catch(error => {
                console.error('Error:', error);
                messageDiv.textContent = "Network error.";
                messageDiv.className = "message error";
            });
    });
});