// C:\Users\Fuad\Desktop\simple_admin_panel_2026\admin\js\main.js

document.addEventListener('DOMContentLoaded', () => {
    const deleteBtn = document.getElementById('btn-trigger-delete');
    const modalOverlay = document.getElementById('delete-modal');
    const modalCancel = document.getElementById('btn-modal-cancel');
    
    // Open delete modal
    if (deleteBtn && modalOverlay) {
        deleteBtn.addEventListener('click', (e) => {
            e.preventDefault();
            modalOverlay.style.display = 'flex';
            // Force redraw for transition
            setTimeout(() => {
                modalOverlay.classList.add('active');
            }, 10);
        });
    }

    // Close delete modal
    if (modalCancel && modalOverlay) {
        modalCancel.addEventListener('click', (e) => {
            e.preventDefault();
            modalOverlay.classList.remove('active');
            setTimeout(() => {
                modalOverlay.style.display = 'none';
            }, 200); // match transition speed (0.2s)
        });
    }

    // Optional click outside modal to close
    if (modalOverlay) {
        modalOverlay.addEventListener('click', (e) => {
            if (e.target === modalOverlay) {
                modalOverlay.classList.remove('active');
                setTimeout(() => {
                    modalOverlay.style.display = 'none';
                }, 200);
            }
        });
    }
});
