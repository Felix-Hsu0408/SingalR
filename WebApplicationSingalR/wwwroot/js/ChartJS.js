const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect() //自動重連
    .build();

connection.on("ReceiveMessage", (user, message) => {
    const li = document.createElement("li");
    li.textContent = user + ": " + message;
    document.getElementById("messagesList").appendChild(li);
});


connection.on("ReceiveError", (errMsg) => {
    // 顯示錯誤（可改為 UI 顯示，而非 alert）
    alert("Server error: " + errMsg);
});

connection.start();

connection.onreconnecting(error => {
    console.log("重新連線中...", error);
});

connection.onreconnected(connectionId => {
    console.log("已重新連線:", connectionId);
});

connection.onclose(error => {
    console.log("連線關閉:", error);
});

function send() {
    const user = document.getElementById("userInput").value;
    const msg = document.getElementById("messageInput").value;
    const target = document.getElementById("target").value;
    var Obj =
    {
        act: 'Msg',
        to: target,
        content: msg
    };
    var sendmsg = JSON.stringify(Obj);
    connection.invoke("SendMessage", user, sendmsg);
}