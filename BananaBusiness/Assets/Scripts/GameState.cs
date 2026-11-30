public enum GameState
    {
        Inactive,
        InitialPlacement,      // Phase 1: Players placing their initial 4 cards
        CardDraw,              // Phase 2: Drawing a card from deck
        CardSwap,              // Phase 3: Swapping drawn card with one in hand
        CardSteal,             // Phase 4: Stealing a card from opponent
    }