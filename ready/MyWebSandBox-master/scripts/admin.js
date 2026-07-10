(function () {
    const mainUrl = 'https://localhost:7126/api/films/'

    const table_body = document.getElementById('filmsTableBody');
    const counter = document.querySelector('.counter h2');

    const btn_add = document.getElementById('add_btn');
    const btn_edit = document.getElementById('edit_btn');
    const btn_delete = document.getElementById('delete_btn');
    const btn_refresh = document.getElementById('refresh_btn');
    const modal = document.getElementById('modal');
    const modalClose = document.getElementById('modal_close');
    const modalSave = document.getElementById('added-film_btn-save');
    const modalTitle = document.querySelector('.container h1');
    const form = document.getElementById('form');
    const input_title = document.getElementById('title_input');
    const input_description = document.getElementById('description_input');
    const input_year = document.getElementById('year_input');
    const input_PhotoPath = document.getElementById('photo_path');

    let selectedFilmId = null;
    let isEditMode = false;

    //ПЕРЕКЛЮЧЕНИЕ ТЕМЫ
    const themeToggle = document.getElementById('themeToggle');
    let isDark = true; // по умолчанию тёмная

    themeToggle.addEventListener('click', () => {
        const body = document.body;
        if (isDark) {
            body.classList.remove('dark');
            body.classList.add('light');
            themeToggle.textContent = 'LIGHT';
            themeToggle.title = 'Включить тёмную тему';
            localStorage.setItem('theme', 'light');
        } else {
            body.classList.remove('light');
            body.classList.add('dark');
            themeToggle.textContent = 'DARK';
            themeToggle.title = 'Включить светлую тему';
            localStorage.setItem('theme', 'dark');
        }
        isDark = !isDark;
    });

    const savedTheme = localStorage.getItem('theme');
    if (savedTheme === 'light') {
        document.body.classList.remove('dark');
        document.body.classList.add('light');
        themeToggle.textContent = '☀️';
        themeToggle.title = 'Включить тёмную тему';
        isDark = false;
    } else {
        document.body.classList.add('dark');
        themeToggle.textContent = '🌙';
        themeToggle.title = 'Включить светлую тему';
        isDark = true;
    }

    // Получение всех фильмов
    async function getFilms() {
        try {
            const response = await fetch(mainUrl);
            if (!response.ok) {
                throw new Error(`Ошибка: ${response.status}`);
            }
            const films = await response.json();
            return films;
        } catch (error)
        {
            console.error('Ошибка загрузки фильмов:', error);
            // Показываем понятное сообщение пользователю
            if (error.message.includes('Failed to fetch'))
            {
                alert('Не удалось подключиться к серверу. Убедитесь, что сервер запущен.');
            }
            return [];
        }
    }

    // Отображение фильмов в таблице
    async function renderFilms() {
        const films = await getFilms();
        table_body.innerHTML = '';

        if (films.length === 0) {
            // Если фильмов нет, показываем сообщение
            const row = document.createElement('tr');
            row.innerHTML = `<td colspan="5" style="text-align: center; padding: 20px;">Нет фильмов в базе данных</td>`;
            table_body.appendChild(row);
            counter.textContent = `Фильмов: 0`;
            return;
        }

        films.forEach(film => {
            const row = document.createElement('tr');
            row.dataset.id = film.id;
            row.innerHTML = `
                <td>${film.id}</td>
                <td>${film.title}</td>
                <td>${film.description || '-'}</td>
                <td>${film.photoPath || '-'}</td>
                <td>${film.year || '-'}</td>
            `;
            row.addEventListener('click', () => selectRow(row));
            table_body.appendChild(row);
        });

        counter.textContent = `Фильмов: ${films.length}`;
        clearSelection();
    }

    function selectRow(row) {
        document.querySelectorAll('#filmsTableBody tr').forEach(tr => {
            tr.classList.remove('selected');
        });
        row.classList.add('selected');
        selectedFilmId = parseInt(row.dataset.id);
    }

    function clearSelection() {
        document.querySelectorAll('#filmsTableBody tr').forEach(tr => {
            tr.classList.remove('selected');
        });
        selectedFilmId = null;
    }

    function getSelectedFilm() {
        const selectedRow = document.querySelector('#filmsTableBody tr.selected');
        if (!selectedRow) {
            alert('Пожалуйста, выберите фильм из списка');
            return null;
        }
        return {
            id: parseInt(selectedRow.dataset.id),
            title: selectedRow.cells[1].textContent,
            description: selectedRow.cells[2].textContent,
            photoPath: selectedRow.cells[3].textContent,
            year: selectedRow.cells[4].textContent
        };
    }

    // Добавление фильма
    async function addFilm(filmData) {
        try {
            const response = await fetch(mainUrl, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(filmData)
            });
            if (!response.ok) {
                const errorMessage = await response.text();
                throw new Error(`Ошибка: ${response.status} - ${errorMessage}`);
            }
            const film = await response.json();
            console.log(`Фильм "${film.title}" добавлен успешно.`);
            closeModal();
            await renderFilms();
        } catch (error) {
            console.error('Ошибка при добавлении:', error);
            alert('Не удалось добавить фильм: ' + error.message);
        }
    }

    // Редактирование фильма
    async function updateFilm(id, filmData) {
        try {
            const response = await fetch(`${mainUrl}${id}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(filmData)
            });
            if (!response.ok) {
                const errorMessage = await response.text();
                throw new Error(`Ошибка: ${response.status} - ${errorMessage}`);
            }
            console.log(`Фильм с ID ${id} обновлен успешно.`);
            closeModal();
            await renderFilms();
        } catch (error) {
            console.error('Ошибка при обновлении:', error);
            alert('Не удалось обновить фильм: ' + error.message);
        }
    }

    // Удаление фильма
    async function deleteFilm(id) {
        if (!confirm(`Вы уверены, что хотите удалить фильм с ID ${id}?`)) {
            return;
        }
        try {
            const response = await fetch(`${mainUrl}${id}`, {
                method: 'DELETE'
            });
            if (!response.ok) {
                const errorMessage = await response.text();
                throw new Error(`Ошибка: ${response.status} - ${errorMessage}`);
            }
            console.log(`Фильм с ID ${id} удален успешно.`);
            await renderFilms();
        } catch (error) {
            console.error('Ошибка при удалении:', error);
            alert('Не удалось удалить фильм: ' + error.message);
        }
    }

    function openModal(mode = 'add') {
        isEditMode = mode === 'edit';

        // ИСПРАВЛЕНО: проверяем, что form существует и имеет метод reset
        if (form && form.reset) {
            form.reset();
        } else {
            // Ручная очистка полей, если form.reset не работает
            input_title.value = '';
            input_description.value = '';
            input_year.value = '';
            input_PhotoPath.value = '';
        }

        const modalTitle = document.querySelector('.modal-content h2');
        if (modalTitle) {
            modalTitle.textContent = isEditMode ? 'Редактирование фильма' : 'Добавление фильма';
        }
        modalSave.textContent = isEditMode ? 'Обновить' : 'Сохранить';

        if (isEditMode) {
            const film = getSelectedFilm();
            if (!film) return;
            input_title.value = film.title;
            input_description.value = film.description !== '-' ? film.description : '';
            input_year.value = film.year !== '-' ? film.year : '';
            input_PhotoPath.value = film.photoPath !== '-' ? film.photoPath : '';
        }

        modal.classList.add('open');
        console.log(`Модальное окно открыто в режиме ${mode}`);
    }

    function closeModal() {
        modal.classList.remove('open');
        isEditMode = false;
        if (form && form.reset) {
            form.reset();
        }
        console.log('Модальное окно закрыто.');
    }

    // Добавление
    btn_add.addEventListener('click', () => openModal('add'));

    // Редактирование
    btn_edit.addEventListener('click', () => {
        if (!selectedFilmId) {
            alert('Пожалуйста, выберите фильм для редактирования');
            return;
        }
        openModal('edit');
    });

    // Удаление
    btn_delete.addEventListener('click', () => {
        if (!selectedFilmId) {
            alert('Пожалуйста, выберите фильм для удаления');
            return;
        }
        deleteFilm(selectedFilmId);
    });

    btn_refresh.addEventListener('click', async () => {
        await renderFilms();
        console.log('Список фильмов обновлен');
    });

    modalClose.addEventListener('click', closeModal);

    modal.addEventListener('click', (e) => {
        if (e.target === modal) {
            closeModal();
        }
    });

    modalSave.addEventListener('click', function(e) {
        e.preventDefault();

        const title = input_title.value.trim();
        const description = input_description.value.trim();
        const year = input_year.value.trim();
        const photoPath = input_PhotoPath.value.trim();

        if (!title) {
            alert('Название фильма обязательно для заполнения');
            return;
        }

        if (isEditMode && selectedFilmId) {
            const filmData = {id:selectedFilmId, title, description, year, photoPath };
            updateFilm(selectedFilmId, filmData);
        } else {
            const filmData = {title, description, year, photoPath };
            addFilm(filmData);
        }
    });
    renderFilms();

})();