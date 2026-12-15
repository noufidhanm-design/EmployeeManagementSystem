// <reference path="pages/loginreg.jsx" />
// <reference path="pages/loginreg.jsx" />





import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";

import Layout from "./Pages/Layout";
import Dashboard from "./Pages/Dashboard";
import Employee from "./Pages/Employee";
import Department from "./Pages/Department";
import DepartmentList from "./Pages/DepartmentList";
import Designation from "./Pages/Designation";
import DesignationList from "./Pages/DesignationList";
import Attendance from "./Pages/AttendanceMngt";
import EmployeeList from "./Pages/EmployeeList";
import Leave from "./Pages/LeaveManagement";
import LoginReg from "./Pages/LoginReg";
import Login from "./Pages/Login";

function App() {
    return (
        <BrowserRouter>
            <Routes>
                <Route path="/" element={<Navigate to="/login" />} />

                {/* Login and Registration */}
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<LoginReg />} />
                <Route element={<Layout />}>
                    {/*<Route path="/login" element={<Employee />} />*/}
                    <Route path="/dashboard" element={<Dashboard />} />
                    <Route path="/employee" element={<Employee />} />
                    <Route path="/departments" element={<Department />} />
                    <Route path="/departmentList" element={<DepartmentList />} />
                    <Route path="/designations" element={<Designation />} />
                    <Route path="/designationList" element={<DesignationList />} />

                    <Route path="/attendance" element={<Attendance />} />
                    <Route path="/employee/edit/:id" element={<Employee />} />
                    <Route path="/employee-list" element={<EmployeeList />} />
                    <Route path="/LeaveManagement" element={<Leave />} />

                </Route>

            </Routes>
        </BrowserRouter>
    );
}

export default App;


//import LoginReg from "./Pages/LoginReg";
///*import Hello from "./Pages/LoginReg";*/
//function App() {
//    return <LoginReg />
   
 
//}
//export default App;