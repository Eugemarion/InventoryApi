import axios from "axios";

const http = axios.create({
    baseURL: "https://localhost:7212",
});

// 👉 interceptor: agrega el token automáticamente
http.interceptors.request.use(
    (config) => {
        const token = localStorage.getItem("token");
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => Promise.reject(error)
);

export default http;
