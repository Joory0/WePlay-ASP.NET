var gameNumber = 1;

//  Functions and Events =====
function startHome() {
    showGreeting();
    addGamePicture();

}

// ===== Logo hover on the home page =====
function zoomPicture() {
    document.getElementById("logoPic").style.boxShadow = "0px 0px 15px #39FF88";
    document.getElementById("logoPic").style.borderRadius = "10px";
}

function resetPicture() {
    document.getElementById("logoPic").style.boxShadow = "";
    document.getElementById("logoPic").style.borderRadius = "";
}

// ===== Greeting by time of day =====
function showGreeting() {
    var now = new Date();
    var hour = now.getHours();
    var greeting;

    if (hour < 12)
        greeting = "Good Morning";
    else if (hour < 18)
        greeting = "Good Afternoon";
    else
        greeting = "Good Evening";

    document.getElementById("idea").innerHTML =
        "<h2 id='greeting' style='color: #549554;'>" + greeting +
        ", gamer! Ready for today's matches?</h2>" +
        document.getElementById("idea").innerHTML;
}

// ===== Game of the day picture  =====

function getGameName(number) {
    switch (number) {
        case 1:
            return "Valorant";
        case 2:
            return "Rocket League";
        case 3:
            return "EA SPORTS FC";
        default:
            return "Dota 2";
    }
}

function getGameColor(number) {
    switch (number) {
        case 1:
            return "#ff4655";
        case 2:
            return "#0078f2";
        case 3:
            return "#1db954";
        default:
            return "#c23c2a";
    }
}

function addGamePicture() {
    document.getElementById("idea").innerHTML +=
        "<div id='gameBox'></div>" +
        "<p id='gameText'></p>" +
        "<p id='nextGames'></p>" +
        "<p><small>Click the picture to see the next game.</small></p>";

    showGame();
}

function showGame() {
    var name = getGameName(gameNumber);
    var color = getGameColor(gameNumber);
    var list = "";
    var next = gameNumber;
    var count = 1;

    // Nouf: added / at the start of the picture path so it loads from wwwroot/images on any page address
    document.getElementById("gameBox").innerHTML =
        "<img src='/images/game" + gameNumber + ".png' alt='" + name + "' " +
        "width='300' height='100' onclick='nextGame()' " +
        "onmouseover='zoomGame(this)' onmouseout='resetGame(this)'>";

    document.getElementById("gameText").innerHTML =
        "<strong>Game of the day:</strong> " + name;
    document.getElementById("gameText").style.color = color;

    while (count <= 3) {
        next++;
        if (next > 4)
            next = 1;

        list += getGameName(next);
        if (count < 3)
            list += ", ";

        count++;
    }

    document.getElementById("nextGames").innerHTML = "Coming up next: " + list;
}

function nextGame() {
    gameNumber++;
    if (gameNumber > 4)
        gameNumber = 1;

    showGame();
}

function zoomGame(picture) {
    var color = getGameColor(gameNumber);

    picture.style.width = "330px";
    picture.style.height = "110px";
    picture.style.border = "3px solid " + color;
    picture.style.borderRadius = "14px";
    picture.style.boxShadow = "0px 0px 15px " + color;
}

function resetGame(picture) {
    picture.style.width = "300px";
    picture.style.height = "100px";
    picture.style.border = "";
    picture.style.borderRadius = "";
    picture.style.boxShadow = "";
}

// ===== Nouf: Add / Edit Match form validation =====
// Nouf: checks the match form before it is sent, shows an alert and stops the form if something is wrong
function validateMatch() {
    // Nouf: read the value of each box in the form
    var date = document.forms["matchForm"]["Date"].value;
    var time = document.forms["matchForm"]["Time"].value;
    var game = document.forms["matchForm"]["Game"].value;
    var team1 = document.forms["matchForm"]["Team1"].value;
    var team2 = document.forms["matchForm"]["Team2"].value;

    // Nouf: the date must not be empty
    if (date == "") {
        window.alert("Please choose the match date.");
        return false;
    }
    // Nouf: the time must not be empty
    if (time == "") {
        window.alert("Please enter the match time.");
        return false;
    }
    // Nouf: the game name must not be empty
    if (game == "") {
        window.alert("Please enter the game name.");
        return false;
    }
    // Nouf: Team 1 must not be empty
    if (team1 == "") {
        window.alert("Please enter Team 1.");
        return false;
    }
    // Nouf: Team 2 must not be empty
    if (team2 == "") {
        window.alert("Please enter Team 2.");
        return false;
    }
    // Nouf: a team cannot play against itself
    if (team1 == team2) {
        window.alert("Team 1 and Team 2 must be different teams.");
        return false;
    }
    // Nouf: everything is correct, so the form is sent
    return true;
}