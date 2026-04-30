const studentsUrl = "https://localhost:7125/api/Students";
let currentTeacher = null;
let map;
let studentMarkers = {};

window.onload = async function () {
    const teacherData = localStorage.getItem("Teacher");
    if (teacherData) {
        currentTeacher = JSON.parse(teacherData);
        document.getElementById("welcome-message").innerText = `שלום, המורה ${currentTeacher.fullName}`;
    }
    await display();    
};

async function fetchStudents() {
    try {
        const response = await fetch(studentsUrl);
        if (response.ok) return await response.json();
    } catch (error) {
        console.error("Failed to fetch all students:", error);
    }
}

async function getStudentsByTeacherId() {
    if (!currentTeacher) return [];
    try {
        const response = await fetch(`https://localhost:7125/api/Teachers/students/${currentTeacher.idNumber}`);
        if (response.ok) return await response.json();
    } catch (error) {
        console.error("Failed to fetch teacher's students:", error);
    }
    return [];
}

async function display() {
    const allStudents = await fetchStudents();
    if (allStudents) displayList(allStudents, "all-list");

    const myStudents = await getStudentsByTeacherId();
    if (myStudents) displayList(myStudents, "my-list");
}

function displayList(students, elementId) {
    const list = document.getElementById(elementId);
    if (!list) return;
    list.innerHTML = "";

    students.forEach(student => {
        const li = document.createElement("li");
        li.innerHTML = `<a href="#">${student.fullName}</a>`;
        list.appendChild(li);
    });
}

function genericSearch(inputId, listId) {
    let input = document.getElementById(inputId);
    let filter = input.value.toUpperCase();
    let ul = document.getElementById(listId);
    let li = ul.getElementsByTagName('li');

    for (let i = 0; i < li.length; i++) {
        let a = li[i].getElementsByTagName("a")[0];
        let txtValue = a.textContent || a.innerText;
        li[i].style.display = txtValue.toUpperCase().indexOf(filter) > -1 ? "" : "none";
    }
}

function openTab(evt, tabId) {
    let i, tabcontent, tablinks;
    tabcontent = document.getElementsByClassName("tabcontent");
    for (i = 0; i < tabcontent.length; i++) {
        tabcontent[i].style.display = "none";
    }
    tablinks = document.getElementsByClassName("tablinks");
    for (i = 0; i < tablinks.length; i++) {
        tablinks[i].className = tablinks[i].className.replace(" active", "");
    }
    document.getElementById(tabId).style.display = "block";
    evt.currentTarget.className += " active";

    if (tabId === 'lets-go') {
        startMap();
    }
}
function startMap() {
    if (map) {
        setTimeout(() => map.invalidateSize(), 100);
        return;
    }

    map = L.map('map').setView([31.771959, 35.217018], 13);

    L.tileLayer('https://{s}.basemaps.cartocdn.com/rastertiles/voyager/{z}/{x}/{y}{r}.png', {
        attribution: '&copy; OpenStreetMap &copy; CartoDB'
    }).addTo(map);

    studentsLocationOnMap();
    setInterval(studentsLocationOnMap, 60000)
}
function logout() {
    localStorage.removeItem("Teacher");
    window.location.href = "index.html";
}

async function studentsLocationOnMap() {
    try {
        const response = await fetch(`https://localhost:7125/api/Teachers/${currentTeacher.idNumber}/students-with-locations`);
        if (response.ok) {
            const studentsLocation = await response.json();

            studentsLocation.forEach(student => {
                if (student.latitude && student.longitude) {

                    if (studentMarkers[student.idNumber]) {
                        studentMarkers[student.idNumber].setLatLng([student.latitude, student.longitude]);
                    }
                    else {
                        const marker = L.marker([student.latitude, student.longitude])
                            .addTo(map)
                            .bindPopup(student.fullName);

                        studentMarkers[student.idNumber] = marker;
                    }
                }
            });
        }
    } catch (error) {
        console.error("Failed to update markers:", error);
    }
}