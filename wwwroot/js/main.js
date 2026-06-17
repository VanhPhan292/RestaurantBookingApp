// Set minimum date to today for date input
document.addEventListener('DOMContentLoaded', function () {
    const dateInput = document.getElementById('BookingDate');
    if (dateInput) {
        const today = new Date().toISOString().split('T')[0];
        dateInput.setAttribute('min', today);
    }

    // Add form validation feedback
    const forms = document.querySelectorAll('.form');
    forms.forEach(form => {
        form.addEventListener('submit', function (e) {
            // Validate phone number format (basic validation)
            const phoneInputs = form.querySelectorAll('input[type="tel"]');
            phoneInputs.forEach(input => {
                if (input.value && !/^\d{10,}$/.test(input.value.replace(/\D/g, ''))) {
                    input.classList.add('input-error');
                }
            });
        });
    });

    // Auto-hide alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.opacity = '0';
            alert.style.transition = 'opacity 0.3s ease';
            setTimeout(() => {
                alert.style.display = 'none';
            }, 300);
        }, 5000);
    });
});

// Format phone number input
function formatPhoneNumber(input) {
    input.value = input.value.replace(/\D/g, '');
}

// Format currency display
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', {
        style: 'currency',
        currency: 'VND'
    }).format(amount);
}

// Confirmation for logout
function confirmLogout(event) {
    if (!confirm('Bạn chắc chắn muốn đăng xuất?')) {
        event.preventDefault();
    }
}
