mergeInto(LibraryManager.library, {
    SubmitScoreToServer: function (score) {
        if (window.submitScoreToServer) {
            window.submitScoreToServer(score);
        }
    },

    RequestRanking: function () {
        if (window.requestRanking) {
            window.requestRanking();
        }
    }
});
