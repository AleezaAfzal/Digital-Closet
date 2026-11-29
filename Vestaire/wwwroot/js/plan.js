document.addEventListener('DOMContentLoaded', function () {
    const contextMenu = document.getElementById('planContextMenu');
    const assignModal = document.getElementById('planAssignModal');
    const datePickerModal = document.getElementById('planDatePickerModal');
    const calendarGrid = document.getElementById('planCalendarGrid');

    let selectedDateForAssign = null;

    // Get all calendar cells
    const calendarCells = document.querySelectorAll('.plan-cal-cell-interactive');

    // Right-click handler on calendar cells
    calendarCells.forEach(cell => {
        cell.addEventListener('contextmenu', (e) => {
            e.preventDefault();
            const dateKey = cell.getAttribute('data-date');
            selectedDateForAssign = dateKey;

            // Position context menu
            contextMenu.style.left = e.clientX + 'px';
            contextMenu.style.top = e.clientY + 'px';
            contextMenu.style.display = 'block';
        });
    });

    // Hide context menu when clicking elsewhere
    document.addEventListener('click', (e) => {
        if (!contextMenu.contains(e.target) && !e.target.closest('.plan-cal-cell-interactive')) {
            contextMenu.style.display = 'none';
        }
    });

    // Assign button in context menu
    document.getElementById('planAssignBtn').addEventListener('click', () => {
        if (selectedDateForAssign) {
            openAssignModal(selectedDateForAssign);
            contextMenu.style.display = 'none';
        }
    });

    // Date picker button in context menu
    document.getElementById('planDatePickerBtn').addEventListener('click', () => {
        openDatePickerModal();
        contextMenu.style.display = 'none';
    });

    // Modal close handlers
    document.getElementById('planModalClose').addEventListener('click', () => {
        assignModal.style.display = 'none';
    });

    document.getElementById('planModalOverlay').addEventListener('click', () => {
        assignModal.style.display = 'none';
    });

    document.getElementById('planDatePickerClose').addEventListener('click', () => {
        datePickerModal.style.display = 'none';
    });

    document.getElementById('planDatePickerOverlay').addEventListener('click', () => {
        datePickerModal.style.display = 'none';
    });

    document.getElementById('planDatePickerCancelBtn').addEventListener('click', () => {
        datePickerModal.style.display = 'none';
    });

    // Date picker select button
    document.getElementById('planDatePickerSelectBtn').addEventListener('click', () => {
        const selectedDate = document.getElementById('planDatePickerInput').value;
        if (selectedDate) {
            // Format date as YYYY-MM-DD (should already be in this format from input[type=date])
            const formattedDate = selectedDate;
            // Navigate to that date
            window.location.href = '?month=' + formattedDate.substring(0, 7) + '&date=' + formattedDate;
        }
    });

    function openAssignModal(dateKey) {
        const parsedDate = new Date(dateKey + 'T00:00:00Z');
        const options = { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' };
        const formattedDate = parsedDate.toLocaleDateString('en-US', options);

        document.getElementById('planModalDateValue').textContent = formattedDate;
        document.getElementById('planAssignModalDateKey').value = dateKey;
        document.getElementById('planAssignModalLookId').value = '';

        assignModal.style.display = 'flex';
    }

    function openDatePickerModal() {
        const today = new Date();
        const year = today.getFullYear();
        const month = String(today.getMonth() + 1).padStart(2, '0');
        const day = String(today.getDate()).padStart(2, '0');
        const todayStr = `${year}-${month}-${day}`;

        document.getElementById('planDatePickerInput').value = todayStr;
        datePickerModal.style.display = 'flex';
    }

    // Also allow Escape key to close modals
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape') {
            assignModal.style.display = 'none';
            datePickerModal.style.display = 'none';
            contextMenu.style.display = 'none';
        }
    });
});
