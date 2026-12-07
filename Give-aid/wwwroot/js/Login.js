document.querySelectorAll('.toggle-pw').forEach(btn => {
    const toggle = () => {
        const input = document.getElementById(btn.dataset.target);
        const icon = btn.querySelector('i');
        const hidden = input.type === 'password';
        input.type = hidden ? 'text' : 'password';
        icon.className = hidden ? 'bi bi-eye-slash' : 'bi bi-eye';
    };
    btn.addEventListener('click', toggle);
    btn.addEventListener('keydown', e => {
        if (e.key === 'Enter' || e.key === ' ') {
            e.preventDefault();
            toggle();
        }
    });
}); 