import React from 'react'
import { Typography, Box } from '@mui/material'

const Footer = () => (
    <Box sx={{ width:'100%', display: 'flex', flexDirection: 'column-reverse', alignItems:'center'}}> 
        <Typography variant="caption" display="block" gutterBottom>
        Copyright © <strong> 2022</strong> 
        </Typography>                 
    </Box> 
)

export default Footer