let events = [
    { title: "Annual Meeting", desc: "Discuss society plans", count: 0 },
    { title: "Yoga Practise", desc: "Yoga Asanas activity", count: 0 },
    { title: "Badminton Tournament", desc: "Play and have fun", count: 0 }
];

let selectedEventIndex = null;

const eventList = document.getElementById("eventList");
const eventTitle = document.getElementById("eventTitle");
const eventDesc = document.getElementById("eventDesc");
const countSpan = document.getElementById("count");
const registerBtn = document.getElementById("registerBtn");
const unregisterBtn = document.getElementById("unregisterBtn");
const addEventBtn = document.getElementById("addEventBtn");

function renderEvents() {
    eventList.innerHTML = "";

    events.forEach((event, index) => {
        const li = document.createElement("li");
        li.textContent = event.title;

        if (index === selectedEventIndex) {
            li.classList.add("selected");
        }

        li.onclick = () => selectEvent(index);
        eventList.appendChild(li);
    });
}

function selectEvent(index) {
    selectedEventIndex = index;

    eventTitle.textContent = events[index].title;
    eventDesc.textContent = events[index].desc;
    countSpan.textContent = events[index].count;

    renderEvents();
}

registerBtn.onclick = () => {
    if (selectedEventIndex === null) {
        alert("Please select an event first");
        return;
    }

    events[selectedEventIndex].count++;
    countSpan.textContent = events[selectedEventIndex].count;
};

unregisterBtn.onclick = () => {
    if (selectedEventIndex === null) {
        alert("Please select an event first");
        return;
    }

    if (events[selectedEventIndex].count > 0) {
        events[selectedEventIndex].count--;
        countSpan.textContent = events[selectedEventIndex].count;
    }
};

addEventBtn.onclick = () => {
    const title = prompt("Enter event title");
    const desc = prompt("Enter event description");

    if (title && desc) {
        events.push({ title, desc, count: 0 });
        renderEvents();
    }
};

renderEvents();
