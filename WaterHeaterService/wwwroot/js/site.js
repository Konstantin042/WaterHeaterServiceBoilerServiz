// Water Heater Service Management System - JavaScript

// Auto-hide alerts after 5 seconds
document.addEventListener('DOMContentLoaded', function() {
    const alerts = document.querySelectorAll('.alert-dismissible');
    
    alerts.forEach(function(alert) {
        setTimeout(function() {
            alert.style.opacity = '0';
            alert.style.transition = 'opacity 0.5s ease';
            setTimeout(function() {
                alert.style.display = 'none';
            }, 500);
        }, 5000);
    });
});

// Confirm delete action
function confirmDelete(message) {
    return confirm(message || 'Сигурни ли сте, че искате да изтриете този запис?');
}

// Preview image before upload
function previewImage(input, previewId) {
    const preview = document.getElementById(previewId);
    
    if (input.files && input.files[0]) {
        const reader = new FileReader();
        
        reader.onload = function(e) {
            preview.src = e.target.result;
            preview.style.display = 'block';
        };
        
        reader.readAsDataURL(input.files[0]);
    }
}

// Toggle mobile navigation
function toggleNavbar() {
    const navbar = document.getElementById('navbarNav');
    navbar.classList.toggle('show');
}

// Close navbar when clicking outside
document.addEventListener('click', function(event) {
    const navbar = document.getElementById('navbarNav');
    const toggle = document.querySelector('.navbar-toggle');
    
    if (navbar && toggle && !navbar.contains(event.target) && !toggle.contains(event.target)) {
        navbar.classList.remove('show');
    }
});
