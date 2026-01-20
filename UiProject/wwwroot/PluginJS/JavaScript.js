let AlertPlugins = {
     DeletePluginfunction: function (redirectUrl) {  
        Swal.fire({
            title: "Are you sure?",        
            text: "You won't be able to revert this!",  
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d33",
            cancelButtonColor: "#3085d6",
            confirmButtonText: "Yes, delete it!"
        }).then((result) => {
            if (result.isConfirmed) {
                if (redirectUrl) {
                    window.location.href = redirectUrl;
                } else {
                    console.error("Redirect URL is missing for DeletePluginfunction.");
                    Swal.fire("Error", "Could not complete operation: Redirect URL missing.", "error");
                }
            } else if (result.dismiss === Swal.DismissReason.cancel || result.isDenied) {
                Swal.fire(
                    "Cancelled",
                    "The deletion operation has been cancelled.",
                    "info"
                );
            }
        });
    },

    // الدوال الأخرى (success, ErrorFunction)
    success: function (title = "Success!", text = "Operation completed successfully!", footer = null) {
        Swal.fire({
            icon: "success",
            title: title,
            text: text,
            footer: footer
        });
    },
    ErrorFunction: function (title = "Oops...", text = "Something went wrong!", footer = '<a href="#">Why do I have this issue?</a>') {
        Swal.fire({
            icon: "error",
            title: title,
            text: text,
            footer: footer
        });
    }
};