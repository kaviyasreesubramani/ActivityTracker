window.scrollToLogForm = id => {
    document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'start' });
};
