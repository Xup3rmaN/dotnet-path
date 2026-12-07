int[] votes = new int[3];          // голоса за варианты 1, 2, 3 — все по 0
int[] ballots = { 2, 1, 2, 3, 2 }; // кто за что голосовал

foreach (int choice in ballots)
    votes[choice - 1]++;
