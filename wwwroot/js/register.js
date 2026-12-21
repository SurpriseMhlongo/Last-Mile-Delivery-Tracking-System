// Registration form role-based field visibility
document.addEventListener('DOMContentLoaded', function () {
    const roleSelect = document.getElementById('role');

    if (!roleSelect) return;

    const commonDiv = document.getElementById('commonFields');
    const customerDiv = document.getElementById('customerFields');
    const merchantDiv = document.getElementById('merchantFields');
    const courierDiv = document.getElementById('courierFields');
    const passwordDiv = document.getElementById('passwordFields');
    const submitDiv = document.getElementById('submitButton');

    function hideAll() {
        if (commonDiv) commonDiv.style.display = 'none';
        if (customerDiv) customerDiv.style.display = 'none';
        if (merchantDiv) merchantDiv.style.display = 'none';
        if (courierDiv) courierDiv.style.display = 'none';
        if (passwordDiv) passwordDiv.style.display = 'none';
        if (submitDiv) submitDiv.style.display = 'none';
    }

    roleSelect.addEventListener('change', function () {
        hideAll();

        if (this.value === 'Customer') {
            if (commonDiv) commonDiv.style.display = 'block';
            if (customerDiv) customerDiv.style.display = 'block';
            if (passwordDiv) passwordDiv.style.display = 'block';
            if (submitDiv) submitDiv.style.display = 'block';
        }
        else if (this.value === 'Merchant') {
            if (commonDiv) commonDiv.style.display = 'block';
            if (merchantDiv) merchantDiv.style.display = 'block';
            if (passwordDiv) passwordDiv.style.display = 'block';
            if (submitDiv) submitDiv.style.display = 'block';
        }
        else if (this.value === 'Courier') {
            if (commonDiv) commonDiv.style.display = 'block';
            if (courierDiv) courierDiv.style.display = 'block';
            if (passwordDiv) passwordDiv.style.display = 'block';
            if (submitDiv) submitDiv.style.display = 'block';
        }
    });
});