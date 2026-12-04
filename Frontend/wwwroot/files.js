window.collateralFiles = {
    async save(name, stream) {
        const url = URL.createObjectURL(new Blob([await stream.arrayBuffer()]));
        const link = document.createElement("a");
        link.href = url;
        link.download = name;
        link.click();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }
};

window.collateralForms = {
    submit(form) {
        form.requestSubmit();
    },
};
