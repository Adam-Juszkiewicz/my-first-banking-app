window.plaidIntegration = {
    openLink: function (linkToken, dotNetHelper) {

        const handler = Plaid.create({
            token: linkToken,

            onSuccess: function (publicToken, metadata) {
                dotNetHelper.invokeMethodAsync(
                    "OnPlaidSuccess",
                    publicToken
                );
            },

            onExit: function (error, metadata) {
                dotNetHelper.invokeMethodAsync(
                    "OnPlaidExit"
                );
            }
        });

        handler.open();
    }
};
