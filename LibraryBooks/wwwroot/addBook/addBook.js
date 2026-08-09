document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("add-book-form");
    const messageDiv = document.getElementById("form-message");

    form.addEventListener("submit", (e) => {
        // Останавливаем стандартную перезагрузку страницы
        e.preventDefault();

        // Собираем данные из формы
        const formData = new FormData(form);
        const bookData = {
            title: formData.get("title"),
            author: formData.get("author"),
            description: formData.get("description")
        };

        // Отправляем реальный POST-запрос на твой C# контроллер
        fetch('/book/add', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(bookData)
        })
            .then(response => {
                if (response.ok) {
                    // Если C# вернул Ok()
                    messageDiv.textContent = "Book saved successfully!";
                    messageDiv.className = "message success";
                    form.reset();

                    // Автоматически возвращаем пользователя на главную страницу через 1 секунду
                    setTimeout(() => {
                        window.location.href = '/';
                    }, 1000);
                } else {
                    // Если C# вернул ошибку (например, пустые поля)
                    messageDiv.textContent = "Error saving the book. Check the input data.";
                    messageDiv.className = "message error";
                }
            })
            .catch(error => {
                // Если сервер вообще не отвечает
                console.error('Error:', error);
                messageDiv.textContent = "Network error. Is the server running?";
                messageDiv.className = "message error";
            });
    });
});