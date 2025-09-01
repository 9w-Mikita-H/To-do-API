const apiUrl = 'http://localhost:5000/todo';

async function fetchTasks() {
    const res = await fetch(apiUrl);
    const tasks = await res.json();

    const list = document.getElementById('tasks');
    list.innerHTML = '';

    tasks.forEach(t => {
        const li = document.createElement('li');

        // Статус задачи (правый верхний угол)
        const statusDiv = document.createElement('div');
        statusDiv.className = 'task-status';
        statusDiv.textContent = t.isCompleted ? 'Выполнено' : 'В процессе';

        // Заголовок задачи (только id и title, без статуса)
        const titleDiv = document.createElement('div');
        titleDiv.className = 'task-title';
        titleDiv.textContent = `${t.id}: ${t.title}`;

        // Контейнер кнопок
        const btnDiv = document.createElement('div');
        btnDiv.className = 'task-buttons';

        // Кнопки
        const editBtn = document.createElement('button');
        editBtn.textContent = 'Изменить';
        editBtn.onclick = () => editTaskTitle(t);

        const toggleBtn = document.createElement('button');
        toggleBtn.textContent = t.isCompleted ? 'Вернуть в процесс' : 'Выполнить';
        toggleBtn.onclick = () => toggleTaskStatus(t);

        const delBtn = document.createElement('button');
        delBtn.textContent = 'Удалить';
        delBtn.onclick = () => deleteTask(t.id);

        btnDiv.appendChild(editBtn);
        btnDiv.appendChild(toggleBtn);
        btnDiv.appendChild(delBtn);

        // Добавляем всё в li
        li.appendChild(statusDiv);
        li.appendChild(titleDiv);
        li.appendChild(btnDiv);

        list.appendChild(li);
    });
}

async function addTask() {
    const input = document.getElementById('newTaskTitle');
    const title = input.value.trim();
    if (!title) return alert('Введите название задачи');

    await fetch(apiUrl, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title, isCompleted: false })
    });

    input.value = '';
    fetchTasks();
}

async function deleteTask(id) {
    await fetch(`${apiUrl}/${id}`, { method: 'DELETE' });
    fetchTasks();
}

async function toggleTaskStatus(task) {
    await fetch(`${apiUrl}/${task.id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title: task.title, isCompleted: !task.isCompleted })
    });
    fetchTasks();
}

async function editTaskTitle(task) {
    const newTitle = prompt('Введите новое название задачи:', task.title);
    if (!newTitle) return;

    await fetch(`${apiUrl}/${task.id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title: newTitle, isCompleted: task.isCompleted })
    });
    fetchTasks();
}

// Автозагрузка задач при старте
fetchTasks();
