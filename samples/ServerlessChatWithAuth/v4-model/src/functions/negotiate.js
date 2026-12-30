const { app, input } = require('@azure/functions');

const signalRAuthentication = {
    hubName: 'default',
    connectionStringSetting: 'AzureSignalRConnectionString',
    userId: '{headers.x-ms-client-principal-id}',
    idToken: '{headers.x-ms-token-aad-id-token}',
    claimTypeList: ['name', 'roles'],
    authenticationExpiresOnClaimType: 'exp',
};

const inputSignalR = input.generic({
    ...signalRAuthentication,
    type: 'signalRConnectionInfo',
    name: 'connectionInfo',
    enableAuthenticationRefresh: true,
    closeOnAuthenticationExpiration: true,
});

const refreshSignalR = input.generic({
    ...signalRAuthentication,
    type: 'signalRRefresh',
    name: 'refreshResult',
});

app.post('negotiate', {
    authLevel: 'anonymous',
    handler: (request, context) => {
        const connectionInfo = context.extraInputs.get(inputSignalR);
        return connectionInfo ? { jsonBody: connectionInfo } : { status: 401 };
    },
    route: 'negotiate',
    extraInputs: [inputSignalR],
});

app.post('refresh', {
    authLevel: 'anonymous',
    handler: (request, context) => {
        const { statusCode, connectionInfo } = context.extraInputs.get(refreshSignalR);
        if (statusCode !== 200) {
            return { status: statusCode };
        }

        const { accessToken, tokenLifetimeSeconds } = connectionInfo;
        return { jsonBody: { accessToken, tokenLifetimeSeconds } };
    },
    route: 'refresh',
    extraInputs: [refreshSignalR],
});