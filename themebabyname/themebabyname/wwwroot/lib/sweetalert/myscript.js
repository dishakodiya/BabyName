document.addEventListener("DOMContentLoaded", function () {
    // Attach SweetAlert to all delete buttons with class 'btn-delete'
    const deleteButtons = document.querySelectorAll('.btn-delete');

    deleteButtons.forEach(function (button) {
        button.addEventListener('click', function (event) {
            event.preventDefault(); // Stop form/link from submitting

            const url = this.getAttribute('href'); // for anchor tag
            const form = this.closest('form'); // if using a form

            Swal.fire({
                title: 'Are you sure?',
                text: "This action cannot be undone.",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#3085d6',
                confirmButtonText: 'Yes, delete it!',
                background: '#fff',
                color: '#333'
            }).then((result) => {
                if (result.isConfirmed) {
                    if (form) {
                        form.submit(); // For forms
                    } else if (url) {
                        window.location.href = url; // For anchor links
                    }
                }
            });
        });
    });
});




//function toggleFavorite(button) {
//    const icon = button.querySelector('i');

//    // Toggle icon style
//    icon.classList.toggle('far'); // outline
//    icon.classList.toggle('fas'); // solid

//    // Toggle red color using class on the button itself
//    button.classList.toggle('favorited');
//}

//function toggleFavorite(btn) {
//    btn.classList.toggle("favorited");
//    const icon = btn.querySelector("i");
//    if (btn.classList.contains("favorited")) {
//        icon.classList.remove("far");
//        icon.classList.add("fas");
//    } else {
//        icon.classList.remove("fas");
//        icon.classList.add("far");
//    }
//}
//const apiBaseUrl = "https://localhost:7205/api";

//function toggleFavorite(btn, nameId) {
//    btn.classList.toggle("favorited");
//    const icon = btn.querySelector("i");
//    const userId = 1; // TODO: replace with logged-in user ID

//    const apiBase = "https://localhost:7205/api/Favorite"; // <-- point to API

//    if (btn.classList.contains("favorited")) {
//        // Change to filled heart
//        icon.classList.remove("far");
//        icon.classList.add("fas");

//        // Call API to ADD favorite
//        fetch(`${apiBase}/${userId}/${nameId}`, { method: "POST" })
//            .then(res => {
//                if (!res.ok) throw new Error("Failed to add favorite");
//                return res.json();
//            })
//            .then(data => console.log("✅ Added to favorites:", data))
//            .catch(err => console.error(err));
//    } else {
//        // Change to outlined heart
//        icon.classList.remove("fas");
//        icon.classList.add("far");

//        // Call API to REMOVE favorite
//        fetch(`${apiBase}/${userId}/${nameId}`, { method: "DELETE" })
//            .then(res => {
//                if (!res.ok) throw new Error("Failed to remove favorite");
//                console.log("❌ Removed from favorites");
//            })
//            .catch(err => console.error(err));
//    }
//}
