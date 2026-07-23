function game() {
    return {
        board: Array(9).fill(''),
        currentTurn: 'X',
        gameOver: false,
        winner: null,
        gameId: null,
        myPlayer: null,
        initializationPromise: null,
        pollIntervalId: null,
        pollIntervalMs: 1000,
        async init() {
            if (!this.initializationPromise) {
                this.initializationPromise = this.loadOrCreateGame();
            }

            await this.initializationPromise;
            this.startPolling();
        },
        startPolling() {
            if (this.pollIntervalId || !this.gameId) {
                return;
            }

            this.pollIntervalId = window.setInterval(async () => {
                await this.refreshGameState();
            }, this.pollIntervalMs);
        },
        async loadOrCreateGame() {
            const response = await fetch('/games/available');
            const joinResponse = await response.json();

            this.gameId = joinResponse.game.id;
            this.myPlayer = this.normalizePlayer(joinResponse.player);
            this.board = this.normalizeBoard(joinResponse.game.board);
            this.currentTurn = this.normalizeTurn(joinResponse.game.currentTurn);
            this.gameOver = joinResponse.game.outcome !== 0;
            this.winner = this.normalizeOutcome(joinResponse.game.outcome);
        },
        async refreshGameState() {
            if (!this.gameId) {
                return;
            }

            const response = await fetch(`/games/${this.gameId}`);

            if (!response.ok) {
                return;
            }

            const game = await response.json();
            this.board = this.normalizeBoard(game.board);
            this.currentTurn = this.normalizeTurn(game.currentTurn);
            this.gameOver = game.outcome !== 0;
            this.winner = this.normalizeOutcome(game.outcome);
        },
        get statusMessage() {
            if (this.winner === 'Draw') {
                return 'It\'s a draw!';
            }

            if (this.winner) {
                return 'Player ' + this.winner + ' wins!';
            }

            if (this.currentTurn === this.myPlayer) {
                return 'Your turn';
            }

            return 'Waiting for opponent';
        },
        get playerMessage() {
            if (!this.myPlayer) {
                return 'Joining game...';
            }

            return 'You are Player ' + this.myPlayer;
        },
        async makeMove(index) {
            if (!this.gameId || this.board[index] !== '' || this.gameOver || this.currentTurn !== this.myPlayer) {
                return;
            }

            const response = await fetch(`/games/${this.gameId}/moves`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({ position: index, player: this.normalizePlayerValue(this.myPlayer) })
            });

            if (!response.ok) {
                return;
            }

            const game = await response.json();
            this.board = this.normalizeBoard(game.board);
            this.currentTurn = this.normalizeTurn(game.currentTurn);
            this.gameOver = game.outcome !== 0;
            this.winner = this.normalizeOutcome(game.outcome);
        },
        normalizeBoard(board) {
            return board.map(cell => {
                if (cell === 1) {
                    return 'X';
                }

                if (cell === 2) {
                    return 'O';
                }

                return '';
            });
        },
        normalizeTurn(turn) {
            return turn === 0 ? 'X' : 'O';
        },
        normalizePlayer(player) {
            return player === 0 ? 'X' : 'O';
        },
        normalizePlayerValue(player) {
            return player === 'X' ? 0 : 1;
        },
        normalizeOutcome(outcome) {
            if (outcome === 1) {
                return 'X';
            }

            if (outcome === 2) {
                return 'O';
            }

            if (outcome === 3) {
                return 'Draw';
            }

            return null;
        },
        async resetGame() {
            this.board = Array(9).fill('');
            this.currentTurn = 'X';
            this.gameOver = false;
            this.winner = null;
            this.initializationPromise = this.loadOrCreateGame();
            await this.initializationPromise;
            this.startPolling();
        }
    };
}
