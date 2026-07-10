document.addEventListener("DOMContentLoaded", function () {
    //То , что выше -> Метод который ожидает полную загрузку HTML документа , перед стартои JS кода.

    //Переменна-ссылка на кнопку (поиск по классу или ID) , конкретно тут по классу
    const themeButton = document.querySelector('.theme-button');
        if (!themeButton)
        {
            console.warn(`Кнопка смены темы , не нашлась... =(`);
            return;
        }

        //Считываю класс у BODY страницы и сохрпаняю его в опер.память
        const savedTheme = localStorage.getItem('theme');

        //Применяю тёмную (Если как-то поставилась тёмная тема при запуске)
        if (savedTheme === 'dark')
        {
            document.body.classList.remove('light');
            document.body.classList.add('dark');
            themeButton.textContent = 'DARK';
        }

        //Обработчик нажатия у кнопки.

        //Принцип следующий:

        //был у страницы тег LIGHT ,
        //Если был, то Light -> удалить
        //Потом назначить DARK
        //И его применить

        //В блоке ELSE -> Наоборот
        themeButton.addEventListener('click', function ()
        {
            if (document.body.classList.contains('dark'))
            {
                document.body.classList.remove('dark');
                document.body.classList.add('light');
                localStorage.setItem('theme', 'light');
                themeButton.textContent = 'LIGHT';
                console.log('Смена темы на : LIGHT');

            }
            else
            {
                document.body.classList.remove('light');
                document.body.classList.add('dark');
                localStorage.setItem('theme', 'dark');
                themeButton.textContent = 'DARK';
                console.log('Смена темы на : DARK');
            }
        });
});
