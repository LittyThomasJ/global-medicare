// Global JavaScript for Global Medicare Application

// Initialize on document ready
document.addEventListener('DOMContentLoaded', function() {
    initializeEventHandlers();
    initializeValidation();
});

/* Event Handlers */
function initializeEventHandlers() {
    // Close alerts
    const alertCloseButtons = document.querySelectorAll('.alert-dismissible .close');
    alertCloseButtons.forEach(button => {
        button.addEventListener('click', function() {
            this.closest('.alert').style.display = 'none';
        });
    });

    // Confirm delete actions
    const deleteButtons = document.querySelectorAll('[data-confirm-delete]');
    deleteButtons.forEach(button => {
        button.addEventListener('click', function(e) {
            if (!confirm('Are you sure you want to delete this record? This action cannot be undone.')) {
                e.preventDefault();
            }
        });
    });

    // Toggle password visibility
    const passwordToggles = document.querySelectorAll('[data-toggle-password]');
    passwordToggles.forEach(button => {
        button.addEventListener('click', function() {
            const input = document.querySelector(this.getAttribute('data-toggle-password'));
            const type = input.getAttribute('type') === 'password' ? 'text' : 'password';
            input.setAttribute('type', type);
            this.textContent = type === 'password' ? 'Show' : 'Hide';
        });
    });
}

/* Form Validation */
function initializeValidation() {
    const forms = document.querySelectorAll('form[novalidate="novalidate"]');
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            if (!this.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();
            }
            this.classList.add('was-validated');
        });
    });
}

/* Utility Functions */
function showAlert(message, type = 'info') {
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible`;
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="close">&times;</button>
    `;
    
    const container = document.querySelector('.container');
    if (container) {
        container.insertBefore(alertDiv, container.firstChild);
        
        const closeBtn = alertDiv.querySelector('.close');
        closeBtn.addEventListener('click', function() {
            alertDiv.style.display = 'none';
        });
        
        // Auto-dismiss after 5 seconds
        setTimeout(() => {
            alertDiv.style.display = 'none';
        }, 5000);
    }
}

function formatDate(date) {
    if (!date) return '';
    const d = new Date(date);
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    const year = d.getFullYear();
    return `${year}-${month}-${day}`;
}

function formatDateTime(datetime) {
    if (!datetime) return '';
    const d = new Date(datetime);
    const time = d.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' });
    return formatDate(d) + ' ' + time;
}

function confirmAction(message = 'Are you sure?') {
    return confirm(message);
}

/* AJAX Helper */
async function fetchData(url, options = {}) {
    try {
        const response = await fetch(url, options);
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        return await response.json();
    } catch (error) {
        console.error('Fetch error:', error);
        showAlert('An error occurred while processing your request.', 'danger');
        throw error;
    }
}

/* Search functionality */
function handleSearch(formSelector) {
    const form = document.querySelector(formSelector);
    if (form) {
        const searchInput = form.querySelector('input[name="searchTerm"]');
        form.addEventListener('submit', function(e) {
            if (!searchInput || !searchInput.value.trim()) {
                e.preventDefault();
                showAlert('Please enter a search term.', 'warning');
            }
        });
    }
}

/* Filter functionality */
function applyFilter(filterName, filterValue) {
    const filterForm = document.querySelector('[data-filter-form]');
    if (filterForm) {
        const input = document.createElement('input');
        input.type = 'hidden';
        input.name = filterName;
        input.value = filterValue;
        filterForm.appendChild(input);
        filterForm.submit();
    }
}

/* Date range filter */
function filterByDateRange(startDate, endDate) {
    const filterForm = document.querySelector('[data-filter-form]');
    if (filterForm) {
        const startInput = document.createElement('input');
        startInput.type = 'hidden';
        startInput.name = 'startDate';
        startInput.value = startDate;
        
        const endInput = document.createElement('input');
        endInput.type = 'hidden';
        endInput.name = 'endDate';
        endInput.value = endDate;
        
        filterForm.appendChild(startInput);
        filterForm.appendChild(endInput);
        filterForm.submit();
    }
}

/* Print functionality */
function printContent(elementId) {
    const printWindow = window.open('', '', 'width=800,height=600');
    const element = document.getElementById(elementId);
    
    if (element) {
        printWindow.document.write('<html><head><title>Print</title>');
        printWindow.document.write('<link rel="stylesheet" href="/css/styles.css" />');
        printWindow.document.write('</head><body>');
        printWindow.document.write(element.innerHTML);
        printWindow.document.write('</body></html>');
        printWindow.document.close();
        printWindow.print();
    }
}

/* Export to CSV */
function exportToCSV(tableId, filename) {
    const table = document.getElementById(tableId);
    if (!table) return;
    
    let csv = [];
    const headers = [];
    
    // Get headers
    table.querySelectorAll('thead th').forEach(header => {
        headers.push(header.textContent.trim());
    });
    csv.push(headers.join(','));
    
    // Get rows
    table.querySelectorAll('tbody tr').forEach(row => {
        const rowData = [];
        row.querySelectorAll('td').forEach((cell, index) => {
            rowData.push('"' + cell.textContent.trim().replace(/"/g, '""') + '"');
        });
        csv.push(rowData.join(','));
    });
    
    // Download
    const csvContent = csv.join('\n');
    const link = document.createElement('a');
    link.setAttribute('href', 'data:text/csv;charset=utf-8,' + encodeURIComponent(csvContent));
    link.setAttribute('download', filename || 'export.csv');
    link.click();
}

/* Debounce function for search */
function debounce(func, delay) {
    let timeoutId;
    return function(...args) {
        clearTimeout(timeoutId);
        timeoutId = setTimeout(() => func(...args), delay);
    };
}

/* Real-time search */
function setupRealtimeSearch(inputSelector, resultsSelector, searchEndpoint) {
    const searchInput = document.querySelector(inputSelector);
    const resultsContainer = document.querySelector(resultsSelector);
    
    if (searchInput && resultsContainer) {
        const performSearch = debounce(async function(searchTerm) {
            if (searchTerm.length < 2) {
                resultsContainer.innerHTML = '';
                return;
            }
            
            try {
                const results = await fetchData(`${searchEndpoint}?term=${encodeURIComponent(searchTerm)}`);
                displaySearchResults(results, resultsContainer);
            } catch (error) {
                console.error('Search error:', error);
            }
        }, 300);
        
        searchInput.addEventListener('input', function() {
            performSearch(this.value);
        });
    }
}

function displaySearchResults(results, container) {
    if (!results || results.length === 0) {
        container.innerHTML = '<p class="text-muted">No results found.</p>';
        return;
    }
    
    let html = '<ul class="list-group">';
    results.forEach(result => {
        html += `<li class="list-group-item"><a href="${result.url}">${result.name}</a></li>`;
    });
    html += '</ul>';
    container.innerHTML = html;
}

/* Loading indicator */
function showLoading() {
    const loader = document.createElement('div');
    loader.className = 'loader';
    loader.innerHTML = '<p>Loading...</p>';
    document.body.appendChild(loader);
    return loader;
}

function hideLoading(loader) {
    if (loader) {
        loader.remove();
    }
}
