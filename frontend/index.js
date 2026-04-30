const studentsUrl = "https://localhost:7125/api/Students";
const teachersUrl = "https://localhost:7125/api/Teachers";

async function fetchStudents() {
    try {
        const response = await fetch(studentsUrl);
        if (response.ok) {
            const students = await response.json();
            console.log("Students from DB:", students);
        }
    } catch (error) {
        console.error("Failed to fetch:", error);
    }
}

async function fetchTeachers() {
    try {
        const response = await fetch(teachersUrl);
        if (response.ok) {
            const teachers = await response.json();
            console.log("Teachers from DB:", teachers);
        }
    } catch (error) {
        console.error("Failed to fetch:", error);
    }
}

async function fillClasses() {
    const response = await fetch("https://localhost:7125/api/Classes");
    const classes = await response.json();
    const selectElement = document.getElementById("student-class");

    classes.forEach(cls => {
        const option = document.createElement("option");
        option.value = cls.id;
        option.textContent = cls.className;
        selectElement.appendChild(option);
    });
}
function switchToTeacherLogin() {
    const title = document.getElementById('main-title');
    const button = document.getElementById('main-button');
    const helperText = document.getElementById('helper-text');
    const classSelect = document.getElementById('student-class');

    title.innerText = "כניסת מורה";
    button.innerText = "התחברי";
    button.onclick = loginTeacher;

    classSelect.style.display = "none";
    helperText.innerHTML = 'עוד לא נרשמת כמורה? <a href="#" onclick="switchToTeacherRegister()">לחצי כאן לרישום</a> | <a href="#" onclick="location.reload()">חזרה לתלמידה</a>';
}

function switchToTeacherRegister() {
    const title = document.getElementById('main-title');
    const button = document.getElementById('main-button');
    const helperText = document.getElementById('helper-text');
    const classSelect = document.getElementById('student-class');

    title.innerText = "רישום מורה";
    button.innerText = "הירשמי כמורה";
    button.onclick = addTeacher;

    classSelect.style.display = "block";

    helperText.innerHTML = 'כבר רשומה? <a href="#" onclick="switchToTeacherLogin()">חזרה לכניסה</a>';
}


async function addStudent() {
    const name = document.getElementById("student-name").value;
    const id = document.getElementById('student-id').value;
    const classId = document.getElementById('student-class').value;

    if (classId === "") { alert("אנא בחרי כיתה"); return; }

    const newStudent = {
        IdNumber: id,
        FullName: name,
        ClassId: parseInt(classId),
        TeacherId: ""
    };

    try {
        const response = await fetch(studentsUrl, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(newStudent)
        });

        if (response.ok) {
            alert("נרשמת בהצלחה!");
            fetchStudents();
        }
        else {
            const errorMessage = await response.text();
            alert(errorMessage);
        }
    }
    catch (error) {
        console.error("Error:", error);
        alert("אירעה שגיאת תקשורת עם השרת.");
    }
    

}

async function addTeacher() {
    const name = document.getElementById("student-name").value;
    const id = document.getElementById('student-id').value;
    const classId = document.getElementById('student-class').value;

    if (classId === "") { alert("אנא בחרי כיתה"); return; }

    const newTeacher = {
        IdNumber: id,
        FullName: name,
        ClassId: parseInt(classId)
    };

    const response = await fetch(teachersUrl, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(newTeacher)
    });

    if (response.ok) {
        alert("המורה נרשמה בהצלחה!");
        fetchTeachers();
    }
}
async function getTeacherById(id) {
    const response = await fetch(`${teachersUrl}/${id}`);

    if (response.ok) {
        const teacher = await response.json();
        console.log("נתוני המורה:", teacher);
        return teacher;
    } else {
        console.error("המורה לא נמצאה");
    }
}

async function loginTeacher() {
    const name = document.getElementById("student-name").value;
    const id = document.getElementById('student-id').value;
    const teacher = await getTeacherById(id);
    if (teacher && teacher.fullName === name) {
        localStorage.setItem("Teacher", JSON.stringify(teacher));
        window.location.href = "teacher.html";
    }
    else {
        alert("שם או תעודת זהות לא נכונים");
    }
}

window.onload = () => {
    fetchStudents();
    fillClasses();
};