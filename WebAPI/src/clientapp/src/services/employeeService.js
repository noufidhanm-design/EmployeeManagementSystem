

import axios from "axios";

const API_URL = `${process.env.REACT_APP_API_URL}/Employees`;
//jwt
const getAuthConfig = () => ({
    headers: {
        Authorization: `Bearer ${localStorage.getItem("token")}`
    }
});

// ✅ Add employee

export const addEmployee = (employeeFormData) => {
    return axios.post(API_URL, employeeFormData, getAuthConfig());
};

// ✅ Get employee by ID (for Edit)
export const getEmployeeById = (id) => {
    return axios.get(`${API_URL}/${id}`, getAuthConfig());
};

//getnext employee id
export const getNextEmployeeId = () => {
    return axios.get(`${API_URL}/next-id`, getAuthConfig());
};

// ✅ Update employee
export const updateEmployee = (id, employeeFormData) => {
    return axios.put(`${API_URL}/${id}`, employeeFormData, getAuthConfig());
};






