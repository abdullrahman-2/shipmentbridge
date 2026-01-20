const CarriersService = {
    GetAll: function (onSuccess, onError) {
        ApiClient.get('/api/Carrier', onSuccess, onError, false);
    },

    GetById: function (id, onSuccess, onError) {
        ApiClient.get(`/api/Carrier/${id}`, onSuccess, onError, false);
    }
};