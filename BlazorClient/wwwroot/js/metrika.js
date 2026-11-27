// Виртуальные просмотры Яндекс.Метрики для Blazor.
//
// Счётчик инициализируется в index.html и сам считает только страницу входа:
// Blazor меняет содержимое без перезагрузки документа, поэтому каждый внутренний
// переход нужно отправить вручную методом ym('hit').
export function trackView(url, counterId) {
    if (typeof window.ym !== 'function' || !counterId) {
        return;
    }

    var target;
    try {
        target = new URL(url, window.location.origin);
    } catch (e) {
        return;
    }

    // Отправляем только путь и query: хеш не создаёт новую страницу, а хост
    // не должен зависеть от www / non-www — иначе один и тот же раздел
    // попадёт в отчёт дважды.
    var path = target.pathname + target.search;

    // Заголовок Blazor выставляет (компонент PageTitle) уже после навигации,
    // поэтому hit отправляем следующим тиком, когда document.title актуален.
    setTimeout(function () {
        // Проверяем ещё раз: за время ожидания счётчик мог быть удалён со страницы.
        if (typeof window.ym !== 'function') {
            return;
        }

        window.ym(counterId, 'hit', path, { title: document.title });
    }, 0);
}