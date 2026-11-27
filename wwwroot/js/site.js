document.querySelectorAll('[data-toggle]').forEach(button => {
    button.addEventListener('click', () => {
        const input = button.previousElementSibling;
        const show = input.type === 'password';
        input.type = show ? 'text' : 'password';
        button.textContent = show ? 'Ocultar' : 'Ver';
    });
});
const search = document.querySelector('#search');
if (search) search.addEventListener('input', () => {
    const text = search.value.toLowerCase();
    document.querySelectorAll('#users tbody tr').forEach(row => {
        row.hidden = !row.cells[0].textContent.toLowerCase().includes(text);
    });
});
