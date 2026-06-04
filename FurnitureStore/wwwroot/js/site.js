const input = document.getElementById("searchInput");
const results = document.getElementById("searchResults");

if (input) {
    input.addEventListener("keyup", function () {

        let value = input.value.trim();

        if (value.length === 0) {
            results.innerHTML = "";
            return;
        }

        fetch(`/Furniture/Search?term=${value}`)
            .then(response => response.json())
            .then(data => {

                let html = "";

                data.forEach(item => {
                    html += `
                        <a href="/Furniture/Details/${item.id}" 
                           class="list-group-item list-group-item-action">
                            ${item.name}
                        </a>
                    `;
                });

                results.innerHTML = html;
            })
            .catch(err => console.log(err));
    });
}