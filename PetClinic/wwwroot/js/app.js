// PetClinic SPA — vanilla JS, hash routing, Pico CSS

const $ = (id) => document.getElementById(id);
const app = () => $("app");

// --- API helpers ---

async function api(url, options) {
    const res = await fetch(url, options);
    if (res.status === 204) return null;
    const body = await res.json();
    if (!res.ok) throw body;
    return body;
}

function jsonPost(url, data) {
    return api(url, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(data) });
}

function jsonPut(url, data) {
    return api(url, { method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify(data) });
}

// --- Rendering helpers ---

function renderErrors(err) {
    if (!err || !err.errors) return "";
    const msgs = Object.entries(err.errors).flatMap(([f, list]) => list.map((m) => `<li>${f}: ${m}</li>`));
    return `<div class="validation-errors"><strong>Please fix the following:</strong><ul>${msgs.join("")}</ul></div>`;
}

function pagination(page, totalPages, base) {
    if (totalPages <= 1) return "";
    const prev = page > 1 ? `<a href="${base}page=${page - 1}" role="button" class="outline">Previous</a>` : "";
    const next = page < totalPages ? `<a href="${base}page=${page + 1}" role="button" class="outline">Next</a>` : "";
    return `<div class="actions" style="justify-content:center;margin-top:1rem">${prev} <span>Page ${page} of ${totalPages}</span> ${next}</div>`;
}

function formatDate(iso) {
    if (!iso) return "";
    return iso.substring(0, 10);
}

// --- Pages ---

function homePage() {
    app().innerHTML = `
        <h2>Welcome to PetClinic</h2>
        <p>A sample application demonstrating a .NET 10 backend with a vanilla JS frontend.</p>
        <div class="grid">
            <a href="#/owners" role="button" class="outline">Find Owners</a>
            <a href="#/vets" role="button" class="outline">Veterinarians</a>
        </div>`;
}

async function ownersPage(params) {
    const lastName = params.get("lastName") || "";
    const page = params.get("page") || "1";
    let html = `<h2>Find Owners</h2>
        <form id="search-form">
            <fieldset role="group">
                <input type="text" name="lastName" placeholder="Last name" value="${lastName}">
                <button type="submit">Find</button>
            </fieldset>
        </form>
        <p><a href="#/owners/new">Add Owner</a></p>`;

    if (lastName !== "" || params.has("page")) {
        try {
            const data = await api(`/api/owners?lastName=${encodeURIComponent(lastName)}&page=${page}`);
            if (data.id && !data.items) {
                location.hash = `#/owners/${data.id}`;
                return;
            }
            const items = data.items || [];
            if (items.length === 0) {
                html += `<p>No owners found.</p>`;
            } else {
                html += `<table><thead><tr><th>Name</th><th>Address</th><th>City</th><th>Telephone</th></tr></thead><tbody>`;
                for (const o of items) {
                    html += `<tr><td><a href="#/owners/${o.id}">${o.firstName} ${o.lastName}</a></td><td>${o.address || ""}</td><td>${o.city}</td><td>${o.telephone}</td></tr>`;
                }
                html += `</tbody></table>`;
                html += pagination(data.page, data.totalPages, `#/owners?lastName=${encodeURIComponent(lastName)}&`);
            }
        } catch (e) {
            html += `<p>Error loading owners.</p>`;
        }
    }

    app().innerHTML = html;
    $("search-form").addEventListener("submit", (e) => {
        e.preventDefault();
        const val = e.target.lastName.value.trim();
        location.hash = `#/owners?lastName=${encodeURIComponent(val)}&page=1`;
    });
}

async function ownerDetailPage(id) {
    try {
        const o = await api(`/api/owners/${id}`);
        let html = `<h2>Owner Information</h2>
            <table><tbody>
                <tr><th>Name</th><td>${o.firstName} ${o.lastName}</td></tr>
                <tr><th>Address</th><td>${o.address}</td></tr>
                <tr><th>City</th><td>${o.city}</td></tr>
                <tr><th>Telephone</th><td>${o.telephone}</td></tr>
            </tbody></table>
            <div class="actions">
                <a href="#/owners/${o.id}/edit" role="button" class="outline">Edit Owner</a>
                <a href="#/owners/${o.id}/pets/new" role="button" class="outline">Add Pet</a>
            </div>
            <h3>Pets and Visits</h3>`;

        if (!o.pets || o.pets.length === 0) {
            html += `<p>No pets registered.</p>`;
        } else {
            for (const p of o.pets) {
                html += `<div class="pet-card"><h4>${p.name}</h4>
                    <p>Birth Date: ${formatDate(p.birthDate)} | Type: ${p.type || ""}</p>
                    <div class="actions">
                        <a href="#/owners/${o.id}/pets/${p.id}/edit" role="button" class="outline secondary">Edit Pet</a>
                        <a href="#/owners/${o.id}/pets/${p.id}/visits/new" role="button" class="outline secondary">Add Visit</a>
                    </div>`;
                if (p.visits && p.visits.length > 0) {
                    html += `<table><thead><tr><th>Date</th><th>Description</th></tr></thead><tbody>`;
                    for (const v of p.visits) {
                        html += `<tr><td>${formatDate(v.date)}</td><td>${v.description}</td></tr>`;
                    }
                    html += `</tbody></table>`;
                }
                html += `</div>`;
            }
        }
        app().innerHTML = html;
    } catch {
        app().innerHTML = `<p>Owner not found.</p>`;
    }
}

function ownerForm(title, owner, action) {
    const o = owner || {};
    return `<h2>${title}</h2><div id="form-errors"></div>
        <form id="owner-form">
            <label>First Name <input name="firstName" value="${o.firstName || ""}" required></label>
            <label>Last Name <input name="lastName" value="${o.lastName || ""}" required></label>
            <label>Address <input name="address" value="${o.address || ""}" required></label>
            <label>City <input name="city" value="${o.city || ""}" required></label>
            <label>Telephone <input name="telephone" value="${o.telephone || ""}" required></label>
            <button type="submit">${action}</button>
        </form>`;
}

function getOwnerFormData(form) {
    return { firstName: form.firstName.value.trim(), lastName: form.lastName.value.trim(), address: form.address.value.trim(), city: form.city.value.trim(), telephone: form.telephone.value.trim() };
}

function newOwnerPage() {
    app().innerHTML = ownerForm("New Owner", null, "Add Owner");
    $("owner-form").addEventListener("submit", async (e) => {
        e.preventDefault();
        try {
            const result = await jsonPost("/api/owners", getOwnerFormData(e.target));
            location.hash = `#/owners/${result.id}`;
        } catch (err) {
            $("form-errors").innerHTML = renderErrors(err);
        }
    });
}

async function editOwnerPage(id) {
    try {
        const o = await api(`/api/owners/${id}`);
        app().innerHTML = ownerForm("Edit Owner", o, "Update Owner");
        $("owner-form").addEventListener("submit", async (e) => {
            e.preventDefault();
            try {
                await jsonPut(`/api/owners/${id}`, getOwnerFormData(e.target));
                location.hash = `#/owners/${id}`;
            } catch (err) {
                $("form-errors").innerHTML = renderErrors(err);
            }
        });
    } catch {
        app().innerHTML = `<p>Owner not found.</p>`;
    }
}

async function petForm(title, ownerId, pet, action) {
    const p = pet || {};
    const types = await api("/api/pettypes");
    const opts = types.map((t) => `<option value="${t.id}" ${t.id === p.typeId ? "selected" : ""}>${t.name}</option>`).join("");
    return `<h2>${title}</h2><div id="form-errors"></div>
        <form id="pet-form">
            <label>Name <input name="name" value="${p.name || ""}" required></label>
            <label>Birth Date <input type="date" name="birthDate" value="${formatDate(p.birthDate)}" required></label>
            <label>Type <select name="typeId" required><option value="">Select...</option>${opts}</select></label>
            <button type="submit">${action}</button>
        </form>`;
}

function getPetFormData(form) {
    return { name: form.name.value.trim(), birthDate: form.birthDate.value, typeId: parseInt(form.typeId.value, 10) };
}

async function newPetPage(ownerId) {
    app().innerHTML = await petForm("New Pet", ownerId, null, "Add Pet");
    $("pet-form").addEventListener("submit", async (e) => {
        e.preventDefault();
        try {
            await jsonPost(`/api/owners/${ownerId}/pets`, getPetFormData(e.target));
            location.hash = `#/owners/${ownerId}`;
        } catch (err) {
            $("form-errors").innerHTML = renderErrors(err);
        }
    });
}

async function editPetPage(ownerId, petId) {
    try {
        const owner = await api(`/api/owners/${ownerId}`);
        const pet = owner.pets.find((p) => p.id === parseInt(petId, 10));
        if (!pet) { app().innerHTML = `<p>Pet not found.</p>`; return; }
        app().innerHTML = await petForm("Edit Pet", ownerId, pet, "Update Pet");
        $("pet-form").addEventListener("submit", async (e) => {
            e.preventDefault();
            try {
                await jsonPut(`/api/owners/${ownerId}/pets/${petId}`, getPetFormData(e.target));
                location.hash = `#/owners/${ownerId}`;
            } catch (err) {
                $("form-errors").innerHTML = renderErrors(err);
            }
        });
    } catch {
        app().innerHTML = `<p>Pet not found.</p>`;
    }
}

function newVisitPage(ownerId, petId) {
    app().innerHTML = `<h2>New Visit</h2><div id="form-errors"></div>
        <form id="visit-form">
            <label>Date <input type="date" name="date" required></label>
            <label>Description <textarea name="description" required></textarea></label>
            <button type="submit">Add Visit</button>
        </form>`;
    $("visit-form").addEventListener("submit", async (e) => {
        e.preventDefault();
        try {
            await jsonPost(`/api/owners/${ownerId}/pets/${petId}/visits`, {
                date: e.target.date.value,
                description: e.target.description.value.trim()
            });
            location.hash = `#/owners/${ownerId}`;
        } catch (err) {
            $("form-errors").innerHTML = renderErrors(err);
        }
    });
}

async function vetsPage(params) {
    const page = params.get("page") || "1";
    try {
        const data = await api(`/api/vets?page=${page}`);
        let html = `<h2>Veterinarians</h2>
            <table><thead><tr><th>Name</th><th>Specialties</th></tr></thead><tbody>`;
        for (const v of data.items || []) {
            const specs = v.specialties && v.specialties.length > 0 ? v.specialties.join(", ") : "none";
            html += `<tr><td>${v.firstName} ${v.lastName}</td><td>${specs}</td></tr>`;
        }
        html += `</tbody></table>`;
        html += pagination(data.page, data.totalPages, "#/vets?");
        app().innerHTML = html;
    } catch {
        app().innerHTML = `<p>Error loading veterinarians.</p>`;
    }
}

// --- Router ---

function parseHash() {
    const raw = location.hash.slice(1) || "/";
    const [path, qs] = raw.split("?");
    return { path, params: new URLSearchParams(qs || "") };
}

async function route() {
    const { path, params } = parseHash();
    const m = path.match;

    if (path === "/" || path === "") return homePage();
    if (path === "/owners/new") return newOwnerPage();
    if (path === "/owners") return ownersPage(params);
    if (path === "/vets") return vetsPage(params);

    let match;
    if ((match = path.match(/^\/owners\/(\d+)\/pets\/(\d+)\/visits\/new$/))) return newVisitPage(match[1], match[2]);
    if ((match = path.match(/^\/owners\/(\d+)\/pets\/(\d+)\/edit$/))) return editPetPage(match[1], match[2]);
    if ((match = path.match(/^\/owners\/(\d+)\/pets\/new$/))) return newPetPage(match[1]);
    if ((match = path.match(/^\/owners\/(\d+)\/edit$/))) return editOwnerPage(match[1]);
    if ((match = path.match(/^\/owners\/(\d+)$/))) return ownerDetailPage(match[1]);

    app().innerHTML = `<p>Page not found.</p>`;
}

window.addEventListener("hashchange", route);
route();
