import api from "./api";

export const loginUser = async (credentials) => {
    const response = await api.post("/Auth/login", credentials);
    return response.data;
};

export const getUserProfile = async () => {
    const response = await api.get("/Auth/profile");
    return response.data;
};