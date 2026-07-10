const BASE_URL = "https://localhost:7126/api/films";

// GET ALL
async function getAllFilms() {
    try {
        const response = await fetch(BASE_URL);
        if (!response.ok) {
            throw new Error(`Ошибка HTTP ${response.status} : ${response.statusText}`);
        }
        const films = await response.json();
        console.log(films);
        return films;
    } catch (error) {
        console.error('Не удалось загрузить фильм(ы)', error);
        return null;
    }
}

// GET by ID
async function getById(id) {
    try {
        const response = await fetch(`${BASE_URL}/${id}`);
        if (!response.ok) {
            throw new Error(`Ошибка HTTP ${response.status} : ${response.statusText}`);
        }
        const film = await response.json();
        console.log(film);
        return film;
    } catch (error) {
        console.error('Не удалось загрузить фильм', error);
        return null;
    }
}

// Создание карточек
function Construct(films) {
    const film_container = document.getElementById('film-container');
    const error_container = document.getElementById('error-container');

    film_container.innerHTML = '';
    error_container.style.display = 'none';

    if (!films) {
        error_container.textContent = 'Не удалось получить фильмы (нет доступа к API). Попробуйте позже.';
        error_container.style.display = 'block';
        return;
    }

    if (films.length === 0) {
        error_container.textContent = 'База данных пуста, фильмов нет. Попробуйте позже.';
        error_container.style.display = 'block';
        return;
    }

    // Фильтруем null-элементы, если они есть
    const validFilms = films.filter(f => f !== null);

    if (validFilms.length === 0) {
        error_container.textContent = 'Не удалось загрузить данные фильмов.';
        error_container.style.display = 'block';
        return;
    }

    validFilms.forEach(f => {
        const card = document.createElement('div');
        card.className = 'movie-card';

        const title = document.createElement('h3');
        title.textContent = `${f.title} (${f.year})`;

        const photopath = document.createElement('img');
        // ИСПРАВЛЕНО: используем правильное имя свойства photoPath
        if (!f.photoPath) {
            photopath.src = '/images/logo.png';
        } else {
            photopath.src = f.photoPath;
        }
        photopath.alt = `Постер к фильму: ${f.title}`;

        const description = document.createElement('p');
        description.textContent = f.description;

        const btn_more = document.createElement('a');
        btn_more.className = 'button';
        btn_more.href = `/pages/F${f.id}_Details.html`;
        btn_more.textContent = 'Подробнее';

        card.appendChild(title);
        card.appendChild(photopath);
        card.appendChild(description);
        card.appendChild(btn_more);

        film_container.appendChild(card);
    });
}

// Загрузить все фильмы
async function loadAllData() {
    const films = await getAllFilms();
    Construct(films);
}

// Загрузить фильм по ID (используется для страницы деталей, но не для обновления списка)
async function loadDataById(id) {
    const film = await getById(id);
    if (film) {
        Construct([film]);
    } else {
        const error_container = document.getElementById('error-container');
        error_container.textContent = 'Фильм с таким ID не найден.';
        error_container.style.display = 'block';
    }
}

// Загружаем все фильмы при старте
document.addEventListener('DOMContentLoaded', loadAllData);