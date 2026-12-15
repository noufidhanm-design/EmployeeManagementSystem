import axios from "axios";

const API_URL = `${process.env.REACT_APP_API_URL}/Auth`;

export const login = (loginData) => {
    return axios.post(
        `${API_URL}/login`,
        loginData,
        {
            headers: {
                "Content-Type": "application/json"
            }
        }
    );
};
// Registration API
export const RegisterUser = (registration) => {
    return axios.post(
        `${API_URL}/Registration`,
        registration,
        {
            headers: {
                "Content-Type": "application/json"
            }
        }
    );
};